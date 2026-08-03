# Escenario 2 - Patrón Bridge

# Diagrama UML

![Bridge](Escenario02.Api/Docs/Diagrama_Escenario_2.png)


## Información General

| Información | Detalle |
|-------------|---------|
| **Asignatura** | Arquitectura de Software I |
| **Actividad** | Actividad 2 - Patrones de Diseño GoF |
| **Patrón implementado** | Bridge |
| **Autor** | Mauro Martínez |
| **Tecnología** | .NET 8 - ASP.NET Core Web API |
| **Arquitectura** | Clean Architecture |
| **Documentación API** | Swagger / OpenAPI |
| **Modelado UML** | PlantUML |

---

# Descripción

Este proyecto implementa el patrón de diseño **Bridge (Puente)** utilizando **ASP.NET Core Web API** y una arquitectura por capas inspirada en **Clean Architecture**.

El objetivo es desacoplar la abstracción (**Notificación**) de su implementación (**Plataforma**), permitiendo que ambas jerarquías evolucionen de forma independiente.

La solución expone un servicio REST documentado mediante **Swagger**, donde es posible seleccionar el tipo de notificación, la plataforma de destino y el mensaje a enviar.

---

# Patrón implementado

## Bridge

El patrón **Bridge** permite separar una abstracción de su implementación para que ambas puedan variar independientemente.

En este escenario existen dos jerarquías independientes:

### Tipos de notificación

- Mensaje
- Alerta
- Advertencia
- Confirmación

### Plataformas

- Web
- Móvil
- Escritorio

Gracias al patrón Bridge es posible combinar cualquier tipo de notificación con cualquier plataforma sin modificar las clases existentes.

---

# Arquitectura

El proyecto sigue una arquitectura por capas.

```
Escenario02
│
├── Escenario02.Api
│
├── Escenario02.Aplicacion
│
├── Escenario02.Dominio
│
└── Escenario02.Infraestructura
```

## Responsabilidad de cada capa

### API

- Expone los endpoints REST.
- Configura Swagger.
- Recibe las solicitudes HTTP.
- Devuelve las respuestas al cliente.

### Aplicación

Contiene:

- Casos de uso.
- DTOs.
- Interfaces.
- Servicios.
- Factory para la creación de notificaciones.

### Dominio

Contiene:

- Implementación del patrón Bridge.
- Interfaces del dominio.
- Enumeraciones.
- Reglas de negocio.

### Infraestructura

Reservada para futuras implementaciones de persistencia o integración con servicios externos.

---

# Tecnologías utilizadas

- .NET 8
- ASP.NET Core Web API
- Swagger / OpenAPI
- C#
- Inyección de Dependencias
- PlantUML

---

# Requisitos

Para ejecutar el proyecto se requiere:

- Visual Studio 2022
- .NET SDK 8
- ASP.NET Core Runtime 8

---

# Estructura del proyecto

```
Escenario02
│
├── Escenario02.Api
│   ├── Controllers
│   ├── Program.cs
│   └── Swagger
│
├── Escenario02.Aplicacion
│   ├── DTOs
│   ├── Factories
│   ├── Interfaces
│   ├── Servicios
│   └── DependencyInjection
│
├── Escenario02.Dominio
│   ├── Bridge
│   ├── Enums
│   ├── Interfaces
│   └── Modelos
│
└── Escenario02.Infraestructura
```

---

# Cómo ejecutar el proyecto

## 1. Abrir la solución

Abrir la solución desde Visual Studio.

## 2. Seleccionar el proyecto de inicio

Seleccionar como **Proyecto de inicio**:

```
Escenario02.Api
```

## 3. Ejecutar

Ejecutar la aplicación mediante:

- F5
- Ctrl + F5

o desde la terminal:

```
dotnet run
```

## 4. Abrir Swagger

Una vez iniciada la aplicación abrir:

```
https://localhost:{PUERTO}/swagger
```

---

# Endpoint disponible

## Enviar notificación

```
POST /api/Bridge
```

### Descripción

Permite enviar una notificación indicando:

- Tipo de notificación.
- Plataforma donde será mostrada.
- Mensaje.

---

# Tipos de notificación

| Valor |
|--------|
| Mensaje |
| Alerta |
| Advertencia |
| Confirmacion |

---

# Plataformas disponibles

| Valor |
|--------|
| Web |
| Movil |
| Escritorio |

---

# Ejemplo de petición

```json
{
  "tipo": "Mensaje",
  "plataforma": "Web",
  "mensaje": "Bienvenido al sistema"
}
```

---

# Respuesta esperada

```json
{
  "tipo": "Mensaje",
  "plataforma": "Web",
  "resultado": "WEB -> Bienvenido al sistema"
}
```

---

# Flujo de ejecución

```
Cliente
   │
   ▼
BridgeController
   │
   ▼
BridgeService
   │
   ▼
NotificacionFactory
   │
   ▼
Notificación + Plataforma
   │
   ▼
Resultado
```

---

# Diagramas UML

El proyecto incluye:

- Diagrama de clases UML.
- Código fuente PlantUML.
- Implementación completa en C#.

---

# Documentación de la API

La API se encuentra documentada mediante Swagger/OpenAPI.

La documentación incluye:

- Descripción del endpoint.
- Parámetros de entrada.
- Modelos Request y Response.
- Tipos de notificación disponibles.
- Plataformas soportadas.
- Códigos de respuesta HTTP.

---

# Principios aplicados

Durante el desarrollo se aplicaron los siguientes principios:

- Clean Architecture.
- Principio de Responsabilidad Única (SRP).
- Principio de Inversión de Dependencias (DIP).
- Separación de responsabilidades.
- Inyección de Dependencias.

Además del patrón principal **Bridge**, se implementó una **Simple Factory** para encapsular la creación de las combinaciones de notificación y plataforma, manteniendo el servicio de aplicación desacoplado de las clases concretas.

---

# Resultado

La aplicación permite:

- Seleccionar un tipo de notificación.
- Seleccionar una plataforma de visualización.
- Enviar un mensaje.
- Obtener la respuesta en formato JSON.
- Visualizar el resultado también en la consola de la aplicación.

---

# Autor

**Oscar Mauricio Dominguez Giraldo**

**Andres Felipe Lara Nieto**

**Johan Alexis Quintero Marin**

**Mauro Ferney Martínez Quiroga**



Maestría en Arquitectura de Software

2026
