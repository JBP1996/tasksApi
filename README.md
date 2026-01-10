# tasksApi

Tasks API

---

## Dados entrega

### Para Executar

1. Clonar o repositório
2. Abrir a aplicação no Visual Studio (ex: Visual Studio 2026 - foi o que utilizei)
3. Compilar a solução
4. Executar na versão http


---

### Decisões Técnicas

- Estrutura de ficheiros organizada utilizando a forma tradicional e que conheco com 3 diretórias Principais (Controllers, Business e Repository) para criar a comunicação entre cada layer da API
  - Controllers --> Para colocar os Controllers da API (neste caso tasks) e dentro deste controller (tasks) todos os endpoints correspondentes utilizando REST
  - Business --> Para colocar todos os Business da API, fazendo correspondência entre o Controller e o Repository e onde seria implementada a lógica de negócio e a manipulação dos dados a serem trocados entre Controller e Repositoy
  - Repository --> Para colocar todos os Repositories da API e onde seria implementada a lógica de comunicação com a Base de dados(Postgres) utilizando o Entity Framework tal como solicitado
  - Enums --> Onde irão estar todos os Enums utilizados a nivel da aplicação (neste caso foi só para o Controller)
  - Models --> Onde irão estar todos os Models utilizdaos a nivel da aplicação (neste caso foi só para o Controller)
 
- Utilização de CORS - Foi permitido todas as requests recebidas para facilitar a comunicação com o frontend sem qualquer restrição
- Tasks Controller - Foi criado um Enumerable com uma pequena lista de dados mock do tipo Tasks Model para facilitar a primeira fase de desenvolvimento e conseguir retornar dados para o frontend

---

### Pontos de Melhoria se Existisse mais tempo

- Corrigir a estrutura de ficheiro e colocar as folders Models e Enums dentro da respectiva Layer (Controller) porque normalmente cada Layer tem os seus respectivos Enums e Models não sendo partilhados com as outras Layers
- Alterar o CORS só para permitir as requests vindas de sitios especificos para não aceitar requests de origens não autorizadas
- Terminar a lógica dos restantes endpoints (Post, Put e Delete) mesmo apontando para o Mock para garantir que funciona corretamente
- Criar o Business e Repository correspondentes ao Controller tasks
- Configurar e fazer ligação com Base de dados
- Colocar dados na Base de dados
- Alterar a lógica do Controller para apontar para o Business correspondente, assim que seja possivel buscar dados à bd
- Implementar a restrição por Roles
- Implementar lógica da autenticação e autorização utilizando oauth junto com jwt
- Corrigir alguma coluna ou alguma situação de estrutura na Base de dados (caso necessário)

---

### Instruções para testar RBAC
Não Implmentado dai não ser necessário instruções

---
