# 📝 BlogCore — Plataforma de Blog en .NET 10

[![.NET Version](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0-purple.svg)](https://learn.microsoft.com/ef/core/)
[![Architecture](https://img.shields.io/badge/Architecture-Layered%20%2F%20DDD-green.svg)]()
[![Pattern](https://img.shields.io/badge/Pattern-Repository%20%26%20Unit%20Of%20Work-orange.svg)]()

**BlogCore** es un sistema de gestión de contenidos y blog de alto rendimiento desarrollado sobre la plataforma **.NET 10**. El proyecto implementa una arquitectura desacoplada por capas que separa estrictamente las responsabilidades del negocio, facilitando el mantenimiento, la escalabilidad y la inyección de dependencias limpias.

---

## 🏛️ Visión General de la Arquitectura

El ecosistema de la solución se divide en cuatro proyectos independientes organizados bajo un enfoque modular:

```text
 ┌────────────────────────────────────────────────────────┐
 │            Capa de Presentación (BlogCore)             │
 │         (Razor Pages / MVC Controladores + Áreas)     │
 └───────────────────────────┬────────────────────────────┘
                             ▼
 ┌────────────────────────────────────────────────────────┐
 │    Capa de Acceso a Datos (AccesoDatos)                │ ◄─── [ Utilidades ]
 │  (EF Core 10 / Repositorios / Unit of Work / Seed)     │      (Constantes CNT)
 └───────────────────────────┬────────────────────────────┘
                             ▼
 ┌────────────────────────────────────────────────────────┐
 │          Capa de Modelos (Models)                      │
 │      (Entidades puras: Articulo, Categoría, etc.)      │
 └────────────────────────────────────────────────────────┘
````
## 🗂️ Desglose de Proyectos y Responsabilidades

La solución está dividida en cuatro proyectos independientes dentro del ecosistema de .NET 10, donde cada uno cumple un rol estricto dentro de la arquitectura por capas:

* **🌐 Capa de Presentación (`BlogCore/`):** * Es el punto de entrada principal de la aplicación (`Program.cs`).
  * Combina la agilidad de **Razor Pages** para las pantallas e interacciones principales junto con controladores **MVC** tradicionales.
  * Organiza el enrutamiento y las vistas mediante **Áreas** bien definidas (`Admin` para la gestión interna de CRUDs y `Cliente` para el consumo de contenido público).
  * Aloja todos los recursos estáticos del frontend (scripts de JavaScript, hojas de estilo CSS y carpetas físicas para las imágenes de artículos o sliders) dentro del directorio protegido `wwwroot/`.

* **💾 Capa de Acceso a Datos (`BlogCoreSolution.AccesoDatos/`):** * Centraliza toda la comunicación con SQL Server utilizando Entity Framework Core.
  * Implementa el contexto de datos `ApplicationDbContext`, el cual extiende de `IdentityDbContext<AplicationUser>` para fusionar las tablas del negocio con el sistema de seguridad.
  * Abstrae la lógica de persistencia mediante el **Patrón Repository** (a través de una interfaz genérica `IRepository<T>` e interfaces específicas por entidad como `ICategoriaRepository`).
  * Expone el patrón **Unit of Work** (`IContenedorTrabajo` / `ContenedorTrabajo`) para agrupar múltiples transacciones y asegurar que operaciones complejas se guarden de forma atómica mediante un único método `.Save()`.
  * Incluye un `InicializadorBD` encargado de aplicar las migraciones pendientes en el despliegue y realizar la siembra de datos básica (creación de roles del sistema y la cuenta del usuario administrador).

* **📦 Capa de Modelos (`BlogCoreSolution.Models/`):** * Actúa como el núcleo de datos compartidos de la solución.
  * Contiene exclusivamente definiciones de clases puras (POCOs) que mapean directamente con las tablas de la base de datos, tales como `Categoria`, `Articulo` y `Slider`.
  * Hereda y personaliza la identidad de ASP.NET Core mediante la clase `AplicationUser`, permitiendo añadir campos a la tabla de usuarios sin alterar el core del framework de seguridad.

* **🛠️ Capa de Utilidades (`BlogCoreSolution.Utilidades/`):** * Es una biblioteca de clases transversal que sirve como soporte a todos los demás proyectos.
  * Almacena de manera centralizada estructuras de código reutilizables, helpers independientes y constantes globales (agrupadas en la clase estática `CNT`), como por ejemplo las cadenas de texto exactas para la validación y asignación de roles de usuario.
  * ## ⚙️ Patrones y Decisiones Técnicas

El diseño arquitectónico de **BlogCore** se ha fundamentado en la adopción de patrones de diseño de software probados en la industria de desarrollo corporativo con .NET. Estas decisiones mitigan el acoplamiento y elevan la mantenibilidad de la aplicación a largo plazo:

### 🔄 Patrón Repository (Repositorio)
Para evitar que las consultas de LINQ o la sintaxis de Entity Framework Core queden dispersas y duplicadas a lo largo de los controladores o las Razor Pages, se ha encapsulado el acceso a los datos:
* Se define un contrato genérico basal `IRepository<T>` para las operaciones de lectura y escritura comunes (CRUD).
* Se extienden repositorios especializados (`ICategoriaRepository`, `IArticuloRepository`, etc.) para implementar comportamientos particulares de cada entidad, como el método personalizado de actualización `.update(Categoria)`. Esto permite modificar campos específicos en la base de datos de manera controlada y previene la sobreescritura accidental de datos no enviados desde el formulario.

### 🗃️ Patrón Unit of Work (Unidad de Trabajo)
La persistencia de múltiples repositorios se gestiona de manera centralizada a través de la interfaz `IContenedorTrabajo` y su implementación física `ContenedorTrabajo`. 
* Este patrón actúa como una puerta de enlace única que expone instancias de cada repositorio bajo el mismo contexto de base de datos (`DbContext`).
* Al unificar los repositorios, se garantiza la **atomicidad** de las transacciones complejas. En lugar de confirmar cambios de forma aislada por cada entidad, la aplicación ejecuta todas las operaciones requeridas en memoria y las consolida en la base de datos con una única llamada al método compartido `.Save()`.

### 💉 Inyección de Dependencias (DI) Avanzada
El desacoplamiento entre componentes se gestiona de manera nativa en el archivo de configuración `Program.cs` mediante el motor de inversión de control de ASP.NET Core:
* Se registra tanto `IContenedorTrabajo` como `IInicializadorBD` mediante el ciclo de vida **`AddScoped`**. 
* Esto asegura que las dependencias se instancien y compartan de manera única durante la duración de una misma solicitud HTTP (*HTTP Request*), destruyéndose de forma segura al finalizar la misma para optimizar el uso de recursos y prevenir fugas de memoria.

### 🛡️ Extensión de Seguridad con ASP.NET Core Identity
En lugar de depender del esquema rígido por defecto que provee el framework de autenticación, se tomó la decisión de personalizar la seguridad mediante herencia:
* Se define la entidad `AplicationUser` extendiendo directamente de `IdentityUser`. Esta aproximación otorga flexibilidad absoluta para añadir propiedades adicionales del negocio al perfil del usuario (como direcciones, nombres reales o metadatos de auditoría) sin alterar el funcionamiento del core de autenticación.
* La gestión, verificación e inicialización de los roles de usuario se delegan por completo a la lógica controlada del inicializador de base de datos en el arranque, erradicando los procesos de asignación manual de permisos.

### 🚀 Centralización de Migraciones de Datos
Para conservar la pureza de la capa web de presentación y facilitar la automatización de la integración continua (CI/CD), la gestión del historial de cambios en el esquema de base de datos se encuentra completamente centralizada dentro del proyecto de biblioteca de clases `BlogCoreSolution.AccesoDatos`. Esto permite generar y aplicar *migrations* sin arrastrar código residual de persistencia al frontend.

## 📂 Estructura de Carpetas y Directorios

El código fuente de la solución se organiza de forma rigurosa para mantener la separación de responsabilidades. A continuación, se detalla el mapa del árbol de directorios con el propósito de cada componente:

```text
BlogCoreSolution/
├── 🌐 BlogCore/                               # Capa de Presentación (Proyecto Web Principal)
│   ├── Areas/                                 # Organización de la aplicación en sub-módulos
│   │   ├── Admin/                             # Controladores, Vistas y Páginas de gestión interna (CRUDs)
│   │   └── Cliente/                           # Controladores, Vistas y Páginas del portal público (Consumo)
│   ├── wwwroot/                               # Carpeta raíz para todos los activos estáticos del servidor
│   │   ├── Imagenes/                          # Almacenamiento físico de contenido multimedia
│   │   │   ├── articulos/                     # Imágenes destacadas asociadas a las entradas del blog
│   │   │   └── sliders/                       # Recursos visuales utilizados en el carrusel principal
│   │   └── js/                                # Scripts de JavaScript cliente (tablas, alertas, validaciones)
│   ├── appsettings.json                       # Variables de entorno y cadenas de conexión locales
│   └── Program.cs                             # Pipeline de inicialización HTTP, servicios y arranque del sistema
│
├── 💾 BlogCoreSolution.AccesoDatos/            # Capa de Persistencia (Biblioteca de Clases)
│   ├── Datos/                                 # Componentes centrales de base de datos
│   │   ├── ApplicationDbContext.cs            # Contexto principal de EF Core (Mapeo de tablas e Identity)
│   │   └── Repository/                        # Infraestructura del Patrón de Diseño
│   │       ├── IRepository/                   # Contratos e interfaces genéricas y específicas
│   │       └── Implementacion/                # Clases que ejecutan las consultas LINQ/EF Core y Unit of Work
│   ├── Inicializador/                         # Componentes de automatización del despliegue
│   │   ├── IInicializadorBD.cs                # Interfaz del orquestador de base de datos
│   │   └── InicializadorBD.cs                 # Ejecución de .Migrate() y siembra de usuario administrador/roles
│   └── Migrations/                            # Historial de versiones y scripts generados por EF Core
│
├── 📦 BlogCoreSolution.Models/                 # Capa de Dominio y Entidades (Biblioteca de Clases)
│   ├── Articulo.cs                            # Modelo que define los campos de las publicaciones
│   ├── Categoria.cs                           # Modelo para la clasificación de los artículos
│   ├── Slider.cs                              # Estructura de datos para los banners informativos
│   └── AplicationUser.cs                      # Clase de extensión de propiedades de ASP.NET Core Identity
│
└── 🛠️ BlogCoreSolution.Utilidades/             # Capa Transversal de Soporte (Biblioteca de Clases)
    └── CNT.cs                                 # Clase estática contenedora de las constantes globales (Roles, etc.)
````

