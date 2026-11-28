# Deploy do servidor de testes

O protótipo de rede pode ser hospedado em qualquer plataforma que aceite Docker.

- Build context: raiz do repositório.
- Dockerfile: `Dockerfile`.
- Porta HTTP: `8080`.
- Health check: `/health`.
- WebSocket: `/ws`.

A plataforma precisa encaminhar conexões WebSocket e definir a variável `ASPNETCORE_URLS=http://+:8080` (já definida na imagem).

Depois de publicar, teste `https://SEU-DOMINIO/health`. No cliente Godot, use `wss://SEU-DOMINIO/ws` se o host oferecer HTTPS/TLS.

**Limite desta etapa:** este é um servidor de protótipo em memória. Personagens e sessões são apagados quando o processo reinicia; ainda não é o servidor persistente de produção. Não coloque dados reais ou credenciais nele.
