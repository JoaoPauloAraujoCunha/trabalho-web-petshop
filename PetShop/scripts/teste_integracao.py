"""Teste HTTP real, sem dependências externas. Requer app e PostgreSQL rodando."""
import datetime
import http.cookiejar
import json
import os
import re
import urllib.error
import urllib.parse
import urllib.request
import uuid
from html.parser import HTMLParser

BASE = os.environ.get("PETSHOP_URL", "http://localhost:5080").rstrip("/")
client = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))

class Token(HTMLParser):
    value = None
    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if tag == "input" and attrs.get("name") == "__RequestVerificationToken":
            self.value = attrs.get("value")

def request(method, path, payload=None, form=False):
    headers = {}
    data = None
    if payload is not None:
        if form:
            headers["Content-Type"] = "application/x-www-form-urlencoded"
            data = urllib.parse.urlencode(payload).encode()
        else:
            headers["Content-Type"] = "application/json"
            data = json.dumps(payload).encode()
    req = urllib.request.Request(BASE + path, data=data, headers=headers, method=method)
    try:
        with client.open(req, timeout=15) as res:
            return res.status, res.read().decode(), res.headers
    except urllib.error.HTTPError as res:
        return res.code, res.read().decode(), res.headers

def expect(method, path, status, payload=None, form=False):
    code, body, headers = request(method, path, payload, form)
    assert code == status, f"{method} {path}: esperado {status}, recebido {code}: {body[:400]}"
    return body, headers

def submit(path, values):
    page, _ = expect("GET", path, 200)
    parser = Token()
    parser.feed(page)
    assert parser.value, f"Token antifalsificação ausente: {path}"
    body, _ = expect("POST", path, 200, {**values, "__RequestVerificationToken": parser.value}, True)
    return body

def find_id(html, name):
    match = re.search(r"<tr>\s*<td>(\d+)</td>\s*<td><strong>" + re.escape(name) + r"</strong>", html)
    assert match, f"Registro {name} não encontrado na listagem"
    return int(match.group(1))

def main():
    name = "TestePetShop-" + uuid.uuid4().hex[:12]
    prod_name = name + "-Produto"
    category_id = None
    product_ids = []
    try:
        expect("GET", "/", 200)
        fields = {"Nome": name, "Descricao": "Categoria de teste", "DataCadastro": datetime.date.today().isoformat()}
        page = submit("/Categorias/Criar", fields)
        category_id = find_id(page, name)
        page = submit(f"/Categorias/Editar/{category_id}", {**fields, "Descricao": "Descricao atualizada"})
        assert "Descricao atualizada" in page
        # CRUD MVC de produto, usando vírgula decimal (pt-BR).
        page = submit("/Produtos/Criar", {"Nome": prod_name, "Preco": "19,90", "Quantidade": 2, "CategoriaId": category_id})
        mvc_id = find_id(page, prod_name)
        product_ids.append(mvc_id)
        assert name in page
        page = submit(f"/Produtos/Editar/{mvc_id}", {"Nome": prod_name, "Preco": "25,50", "Quantidade": 3, "CategoriaId": category_id})
        body, _ = expect("GET", f"/api/produtos/{mvc_id}", 200)
        assert json.loads(body)["preco"] == 25.5 and json.loads(body)["quantidade"] == 3
        # API: regras, POST/GET/PUT/DELETE.
        payload = {"nome": prod_name + "-API", "preco": 89.90, "quantidade": 10, "categoriaId": category_id}
        for invalid in ({"preco": -1}, {"preco": 1.234}, {"quantidade": -1}, {"categoriaId": 0}, {"nome": ""}):
            expect("POST", "/api/produtos", 400, {**payload, **invalid})
        body, headers = expect("POST", "/api/produtos", 201, payload)
        item = json.loads(body)
        api_id = item["id"]
        product_ids.append(api_id)
        assert item["categoriaNome"] == name
        assert headers.get("Location", "").lower().endswith(f"/api/produtos/{api_id}")
        body, _ = expect("GET", "/api/produtos", 200)
        assert any(p["id"] == api_id for p in json.loads(body))
        expect("PUT", f"/api/produtos/{api_id}", 204, {**payload, "quantidade": 0})
        body, _ = expect("GET", f"/api/produtos/{api_id}", 200)
        assert json.loads(body)["quantidade"] == 0
        expect("PUT", f"/api/produtos/{api_id}", 400, {**payload, "preco": -1})
        # Categoria vinculada: exclusão bloqueada pela camada de serviço.
        page = submit(f"/Categorias/Excluir/{category_id}", {})
        assert find_id(page, name) == category_id
        assert "vinculados" in page
        # Exclusão MVC e API.
        submit(f"/Produtos/Excluir/{mvc_id}", {})
        expect("GET", f"/api/produtos/{mvc_id}", 404)
        product_ids.remove(mvc_id)
        expect("DELETE", f"/api/produtos/{api_id}", 204)
        expect("GET", f"/api/produtos/{api_id}", 404)
        expect("PUT", f"/api/produtos/{api_id}", 404, payload)
        expect("DELETE", f"/api/produtos/{api_id}", 404)
        product_ids.remove(api_id)
        page = submit(f"/Categorias/Excluir/{category_id}", {})
        assert name not in page
        expect("GET", f"/Categorias/Editar/{category_id}", 404)
        category_id = None
        print("OK: CRUD MVC e API, relacionamento, validações e respostas HTTP.")
    finally:
        for id_ in product_ids:
            try: request("DELETE", f"/api/produtos/{id_}")
            except Exception: pass
        if category_id is not None:
            try: submit(f"/Categorias/Excluir/{category_id}", {})
            except Exception: pass

if __name__ == "__main__":
    main()
