# 📚 Sistemas Distribuidos - Prácticas

¡Bienvenido al repositorio de mis prácticas de la asignatura de **Sistemas Distribuidos**! 🚀

Este repositorio contiene el desarrollo de un **Sistema de Gestión de Biblioteca Distribuido**, implementado progresivamente a lo largo de 4 prácticas, utilizando diferentes tecnologías y paradigmas de comunicación distribuida.

## 🛠️ Tecnologías Utilizadas

A lo largo de las prácticas, el mismo sistema se ha ido adaptando y reimplementando utilizando las siguientes tecnologías:

- **C** y **Sun RPC** (Llamadas a Procedimientos Remotos)
- **Java** y **RMI** (Invocación Remota de Métodos)
- **C#** y **.NET Remoting**
- **C#** y **WCF** (Windows Communication Foundation / Web Services)

---

## 📂 Estructura del Repositorio

### [Práctica 1: C & Sun RPC](./P1)
Implementación inicial del sistema de biblioteca utilizando el lenguaje C y la tecnología clásica de llamadas a procedimientos remotos (Sun RPC). Incluye el desarrollo del cliente, el servidor y la definición de interfaces mediante archivos `.x`.

### [Práctica 2: Java & RMI](./P2)
Evolución del sistema utilizando el paradigma orientado a objetos. Se implementó en Java utilizando RMI (Remote Method Invocation), permitiendo la comunicación entre objetos distribuidos en la red de forma nativa en el ecosistema Java.

### [Práctica 3: C# & .NET Remoting](./P3)
Migración del sistema al ecosistema de Microsoft utilizando C# y la tecnología .NET Remoting. Permite la comunicación eficiente entre aplicaciones .NET distribuidas, implementando el modelo cliente-servidor con clases remotas.

### [Práctica 4: C# & Servicios Web (WCF)](./P4)
Versión final y más moderna del sistema, implementada mediante Servicios Web utilizando WCF en C#. Esta práctica se enfoca en la interoperabilidad, escalabilidad y la estandarización de las comunicaciones mediante SOAP/REST.

---

## 🚀 Cómo ejecutar los proyectos

Cada carpeta contiene su propio proyecto con la estructura requerida por el IDE o lenguaje correspondiente:

1. **P1 (C/RPC):** Requiere un entorno Linux/Unix o WSL con el compilador `gcc` y las herramientas de `rpcgen`. Se compila habitualmente usando `make`.
2. **P2 (Java/RMI):** Proyecto estructurado para IDEs como NetBeans o Eclipse, o compilable vía `ant` / `javac`. Requiere iniciar el registro RMI (`rmiregistry`) antes de levantar el servidor.
3. **P3 & P4 (C#):** Proyectos desarrollados en Visual Studio (`.sln`). Se deben abrir con Visual Studio, restaurar los paquetes (si aplica) y compilar/ejecutar primero el proyecto Servidor y luego el Cliente.

---

## 👨‍💻 Autor

Desarrollado como parte del currículum de la asignatura de Sistemas Distribuidos.
¡Siéntete libre de explorar el código y ver la evolución tecnológica del mismo sistema a través de los años y paradigmas! 🌟
