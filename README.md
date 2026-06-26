# Cocteleria
# 🍸 MixologyHub - Aplicación Web MVC

¡Bienvenido a **MixologyHub**! Este es un proyecto de desarrollo backend diseñado para gestionar recetas y datos de coctelería de manera eficiente. La aplicación fue construida utilizando el patrón de diseño **MVC (Modelo-Vista-Controlador)**, permitiendo una separación de responsabilidades clara y un código altamente escalable.

---

## 🛠️ Tecnologías y Herramientas Utilizadas

Para el desarrollo de esta aplicación se empleó un ecosistema de herramientas modernas, eficientes y enfocadas en el desarrollo local:

* **Lenguaje de Programación:** C# (.NET 8.0) como motor principal del backend.
* **Arquitectura:** ASP.NET Core MVC para la gestión de rutas, controladores y renderizado de vistas.
* **Base de Datos Local:** MySQL administrada localmente a través de **XAMPP** en el puerto `33066`.
* **Mapeador Objeto-Relacional (ORM):** **Entity Framework Core**, utilizando el enfoque *Code-First* para modelar la base de datos directamente desde clases en C# y gestionar los cambios mediante migraciones automáticas.
* **Diseño e Interfaz de Usuario:** **Tailwind CSS** para maquetar vistas modernas, dinámicas y adaptables (Responsive Design).
* **Entorno de Desarrollo (IDE):** Visual Studio Code como editor de código principal.
* **Control de Versiones:** Git y GitHub para el respaldo y seguimiento del historial del proyecto.

---

## 🛡️ Características Clave del Proyecto

* **Persistencia Real de Datos:** Migración completa de almacenamiento temporal en memoria RAM hacia una base de datos física persistente en MySQL.
* **Operaciones CRUD Completas:** Capacidad para **C**rear, **R**eed (Leer), **U**pdate (Editar) y **D**elete (Eliminar) cócteles en tiempo real.
* **Validación de Datos Completa (Blindaje del Servidor):** Implementación de `Data Annotations` en los modelos y evaluaciones con `ModelState.IsValid` en los controladores. Esto evita la inserción de campos vacíos, URLs inválidas o textos corruptos en la base de datos, garantizando una experiencia de usuario segura y libre de errores.
* **Asignación Automatizada de IDs:** Uso de la propiedad *Auto_Increment* de MySQL para delegar la creación de identificadores únicos directamente en el motor de la base de datos.
