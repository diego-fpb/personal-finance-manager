# Personal Finance Manager

Sistema de gestión de finanzas personales desarrollado en ASP.NET Core MVC. Esta aplicación permite a los usuarios llevar un registro organizado de sus servicios, clasificándolos como ingresos o gastos para un mejor control financiero.

## Características Principales

*   **Gestión de Servicios**: Funcionalidad completa para registrar nuevos servicios y editar los existentes.
*   **Categorización**: Clasificación clara de movimientos entre **Ingresos** (Income) y **Gastos** (Expense).
*   **Interfaz Moderna**: Diseño responsivo y limpio utilizando **Bootstrap 5**.
*   **Validaciones**: Verificación de datos robusta utilizando Data Annotations y jQuery Validation.

## Tecnologías Utilizadas

*   **Backend**: ASP.NET Core MVC (C#).
*   **Frontend**: Razor Views (`.cshtml`), HTML5, CSS3.
*   **Estilos y Scripts**: 
    *   Bootstrap 5.3.3
    *   jQuery & jQuery Validation
*   **Base de Datos**: SQL Server (Configurable vía Entity Framework Core).

## Requisitos Previos

Asegúrate de tener instalado lo siguiente antes de comenzar:

*   .NET SDK (Versión 6.0 o superior recomendada).
*   Visual Studio 2022 o Visual Studio Code.
*   SQL Server (LocalDB o SQL Express).

## Instalación y Configuración

1.  **Clonar el repositorio**
    ```bash
    git clone https://github.com/tu-usuario/personalFinanceManager.git
    cd personalFinanceManager
    ```

2.  **Configurar la Base de Datos**
    Verifica el archivo `appsettings.json` (o crea un `appsettings.Development.json` para entorno local) y ajusta la cadena de conexión si es necesario:

    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PersonalFinanceManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true"
    }
    ```

3.  **Aplicar Migraciones** (Si aplica)
    ```bash
    dotnet ef database update
    ```

4.  **Ejecutar la aplicación**
    ```bash
    dotnet run
    ```
    O abre la solución en Visual Studio y presiona `F5`.

## Estructura del Proyecto

*   `Controllers/`: Lógica de negocio y manejo de peticiones (ej. `ServiceController`).
*   `Models/`: Definición de datos y ViewModels (ej. `ServiceVM`).
*   `Views/`: Interfaz de usuario renderizada en el servidor.
*   `wwwroot/`: Archivos estáticos (Librerías de terceros, CSS, JS e imágenes).

## Licencia

Este proyecto está bajo la Licencia MIT.