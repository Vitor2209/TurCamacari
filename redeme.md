# Como rodar o projeto TurCamaçari

Fala irmão, aqui vai o passo a passo pra rodar o projeto no seu PC 👇

---

## 1. Rodar o Frontend (ASP.NET)

Abra a pasta principal do projeto e rode:

dotnet run

Depois acessa no navegador:

http://localhost:5261

---

## 2. Rodar o Backend (Node.js)

Entra na pasta do backend:

cd backend

Instala as dependências:

npm install

---

## 3. Criar o arquivo .env

Dentro da pasta `backend`, cria um arquivo chamado `.env` e coloca isso:

DATABASE_URL=COLOQUE_SUA_URL_DO_BANCO
JWT_SECRET=qualquer_coisa_simples

Se quiser, pode usar Neon (PostgreSQL online).

---

## 4. Rodar o backend

node server.js

Vai rodar em:

http://localhost:3000

---

## 5. IMPORTANTE

Os dois precisam estar rodando ao mesmo tempo:

* Frontend → porta 5261
* Backend → porta 3000

---

## 6. O que já está funcionando

* Cadastro de usuário
* Login
* Formulário de contato (salva no banco)

---

## 7. Se der erro

Confere:

* Se o backend está rodando
* Se o .env está configurado
* Se o banco está conectado

---

Se tiver qualquer problema me chama que eu te ajudo 👍
