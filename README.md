# Examen práctico - Monitoreo y seguridad
El siguiente repositorio contiene los recursos necesarios para experimentar con el monitoreo, la observabilidad y las medidas de seguridad aplicadas a una API basada en controladores y desarrollada sobre .NET.

## Composición de la solución
La solución creada para elaborar y probar la API esta formada por dos proyectos:
* ApiDot con la API Web basada en ASP.NET.
* ApiDot.Test con las clases de prueba basadas en MSTest.

La incorporación de métricas, logs y trazas se logró empleando paquetes de los siguientes espacios de nombre:

* OpenTelemetry: Generación de métricas y exposición para el consumo desde Prometheus.
* Serilog: Generación de logs y almacenamiento en archivos planos.
* Elastic: Adecuación de los logs al formato manejado en el stack ELK.

## Arquitectura herramientas de monitoreo y observabilidad
El entorno de herramientas para el monitoreo y la observabilidad sigue la estructura del siguiente diagrama:
```mermaid
flowchart LR
A["API REST<br/>Backend"] -->|"Logs"| B["Filebeat<br/>Recopilación"]
subgraph ELK["Grupo de contenedores stack ELK"]
B --> C["Logstash<br/>Transformación"]
C --> D["Elasticsearch<br/>Indexación"] --> E["Kibana<br/>Visualización"]
end
A --->|"/metrics"| B1["Prometheus<br/>Recopilación"] 
subgraph METRICS["Grupo de contenedores métricas"]
B1 --> C1["Grafana<br/>Visualización"]
end
style A fill:#dbeafe,stroke:#2563eb,color:#000
style B fill:#bfdbfe,stroke:#2563eb,color:#000
style B1 fill:#bfdbfe,stroke:#2563eb,color:#000
style C fill:#fef3c7,stroke:#d97706,color:#000
style C1 fill:#ede9fe,stroke:#7c3aed,color:#000
style D fill:#d1fae5,stroke:#059669,color:#000
style E fill:#ede9fe,stroke:#7c3aed,color:#000
style B1 fill:#dcfce7,stroke:#16a34a,color:#000
```
Como se puede ver se manejan dos conjunto de herramientas desplegadas dentro de contenedores. El flujo de información entre las herramientas permite recuperar los datos de la API, transformalos y visualizarlos.

## Observabilidad y monitoreo local
La organización mostrada anteriormente puede ser explorada de forma local empleando los recursos del repositorio.
### Preparar el sistema
Tras clonar el repositorio debe preparar el sistema recuperando las dependencias, compilando la solución, y si desea, ejecutando las pruebas:
```
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build --verbosity normal
```
A continuación, para ejecutar la API necesitará definir dos variables de entorno que la API requiere para su funcionamiento. Los valores de dichas variables están a su elección siempre y cuando no se consdieren cadenas vacias:
```
export USERNAME="username"
export PASSWORD="12345"
```
Finalmente puede ejecutar la API desde la carpeta del proyecto correspondiente:
```
dotnet run --project ApiDot/ApiDot.csproj
```
### Conexión con Prometheus y Grafana
Para trabajar con Prometheus y Grafana debe dirigirse a la carpeta **monitoreo** y levantar los contenedores según la configuración del archivo *docker-compose.yaml*:
```
cd monitoreo
docker compose up -d
```
A continuación tendra las herramientas habilitadas en las direcciones **localhost:9090** para Prometheus y **localhost:3000** para grafana.

![Visualización Prometheus.](/assets/image-prometheus.png)

![Visualización Grafana.](/assets/image-grafana.png)
### Conexión con stack ELK
Para levantar las herramientas del stack ELK deberá dirigirse a la carpeta **logging**. Sin embargo antes, deberá cambiar el archivo *docker-compose.yaml* y modificar la configuración del volumen consumido por filebeat en la linea 10:
```
/ruta/absoluta/ApiDot/logs:/var/log/api-dot:ro
```
A pesar de que la ruta es absoluta, los logs siempre se guardarán en la carpeta logs del proyecto ApiDot. Finalmente, levante los contenedores con la configuración actualizada del archivo *docker-compose.yaml*:
```
docker compose up -d
```
A continuación tendra las herramientas habilitadas en las direcciones **localhost:9600** para Logstash, **localhost:9200** para ElasticSearch y **localhost:5601** para Kibana. 

Puede verificar la correcta indexación dirigiendose a la ruta **http://localhost:9200/_cat/indices?v** donde debe figurar el indice de los logs de la API.
![Verificación índices ElasticSearch.](/assets/image-elastic-search.png)
Si el índice de los logs esta disponible entonces será posible su visualización en kibana.
![Verificación índices ElasticSearch.](/assets/image-kibana.png)
## Seguridad en workflows
Dentro del pipeline de CI/CD se integraron distintas medidas de seguridad para asegurar el correcto estado del sistema antes de su puesta en producción.
### Organización del workflow
Los pasos definidos dentro del workflow pueden organizarse en los siguientes grupos
* Clonación y configuración .NET 
* Preparación y escaneo de dependencias (Snyk)
* Compilación y pruebas
* Escaneo del file system
* Verificación de contenedores
* Publicación del release de la API

Si todo el flujo es correcto, incluyendo los escaneos y verificaciones, el workflow finaliza con la publicación para el release, el cual se dispara con un evento de tag.
### Escaneo con Snyk y Trivy
Los escaneos para encontrar vulnerabilidades se realizaron en los siguientes steps:
```
- name: Escaneo de dependencias con Snyk
  env: 
    SNYK_TOKEN: ${{ secrets.SNYK_TOKEN }}
  run: snyk test --all-projects --severity-threshold=high
```
```
- name: Escaneo de file system con Trivy
  uses: aquasecurity/trivy-action@v0.36.0
  with:
    scan-type: fs
    scan-ref: '.'
    ignore-unfixed: true
    severity: 'HIGH,CRITICAL'
    exit-code: '1'
```
### Trabajo sobre contenedores
Esta etapa del workflow comenzó con la verificación de las políticas de seguridad de la **policy**, las cuales permiten analizar distantas partes de la estructura del archivo Dockerfile:
* Reglas comunes de estructura dentro de *docker_buenas_practicas.rego*
* Reglas especificas para el trabajo con .NET dentro de *docker_dotnet*

Posteriormente la verificación de las imagenes de Docker contempló las siguientes etapas:
* Construcción de la imagen con el Dockerfile que superó las verificaciones
* Verificación de la imagen del contenedor con trivy
## Trabajo para producción
Finalmente, al concluir todas las verificaciones se comienza con la publicación de la API y la preparación de los archivos para el release.

Posteriormente, se genera el release con el tag correspondiente y se cargan los archivos preparados.