# HolaMundoDevops

App web "Hola Mundo" en C# (.NET 10), empaquetada con Docker y desplegada automáticamente con GitHub Actions.

- Imagen en Docker Hub: https://hub.docker.com/r/joshuaman230/holamundodevops
- App en producción (Render): https://holamundodevops-latest.onrender.com

## Pipeline (GitHub Actions)

Cada `push` a `main` ejecuta [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml):

1. **build-and-push**: construye la imagen con el `Dockerfile` y la sube a Docker Hub (`latest` y el SHA del commit).
2. **deploy**: llama a la API de Render para desplegar la nueva imagen.

### Secrets necesarios (Settings → Secrets and variables → Actions)

| Secret | Valor |
|---|---|
| `DOCKERHUB_USERNAME` | Usuario de Docker Hub |
| `DOCKERHUB_TOKEN` | Personal Access Token de Docker Hub |
| `RENDER_API_KEY` | API Key de Render |
| `RENDER_SERVICE_ID` | ID del servicio en Render (`srv-...`) |

## Ejecutar localmente

```bash
docker run -d -p 8080:8080 joshuaman230/holamundodevops:latest
```

Abrir http://localhost:8080
