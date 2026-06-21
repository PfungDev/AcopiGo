# Requerimiento de Ingeniería - Plataforma AcopiGO

**Para:** Antigravity (AI Development Assistant)
**Proyecto:** AcopiGO - Plataforma de Acopio y Trazabilidad Agrícola SaaS

## 1. Objetivo del Proyecto
Desarrollar una plataforma tecnológica integral que digitalice y automatice el proceso de acopio de productos agrícolas en campo. La solución eliminará el uso de papel, reducirá los errores humanos en el pesaje, garantizará el cumplimiento fiscal (Guías de Remisión) y mejorará la comunicación con los agricultores de forma inmediata.

## 2. Arquitectura Multi-Tenant (SaaS) y Control de Acceso
Dado que AcopiGO será un nuevo producto SaaS comercializado como servicio e independiente de la base de datos del ERP principal, se requiere un soporte robusto para múltiples clientes. Se deben implementar las siguientes directrices:
* **Aislamiento de Datos (Shared Database, Shared Schema):** Utilizar una base de datos SQL Server única, donde el aislamiento lógico se logre implementando una columna `TenantId` en todas las tablas principales. Se debe forzar el aislamiento utilizando **Global Query Filters** en Entity Framework Core para garantizar que ningún cliente acceda a la información de otro.
* **Gestión de Identidad y Roles (Identity):** Implementar ASP.NET Core Identity. El JWT (JSON Web Token) emitido al iniciar sesión debe contener el `TenantId` como un Claim obligatorio.
* **Estructura de Usuarios:** Soportar los siguientes niveles jerárquicos:
  * *SuperAdmin:* Acceso a la gestión global para crear Tenants (empresas clientes), gestionar suscripciones, cobros y parámetros base.
  * *TenantAdmin (Administrador del Cliente):* Acceso únicamente al panel web de su empresa para gestionar maestros, usuarios supervisores, camiones y consultar reportes.
  * *Supervisor (Usuario Móvil):* Acceso restringido a la aplicación .NET MAUI para operar exclusivamente en campo.

## 3. Stack Tecnológico Exigido
Todo el código fuente debe generarse utilizando estrictamente el ecosistema Microsoft para permitir revisiones y ajustes manuales fluidos por parte de la dirección de ingeniería:
* **Frontend Móvil (Tablets):** .NET MAUI (C# y XAML). Prioridad en rendimiento offline y UI adaptada a exteriores de alto contraste.
* **Frontend Web (Panel Admin):** Blazor WebAssembly o Blazor Server (C#).
* **Backend / API:** ASP.NET Core Web API (.NET 8 o superior).
* **Base de Datos Central:** SQL Server (despliegue proyectado en Azure SQL).
* **Base de Datos Local (Móvil):** SQLite gestionado a través de Entity Framework Core.
* **Autenticación:** ASP.NET Core Identity con JWT.

## 4. Alcance Funcional: Aplicación Móvil en Campo (.NET MAUI)
La aplicación está dirigida a supervisores de acopio que operan en zonas remotas.
* **Trabajo 100% Offline:** Diseñada para operar en zonas agrícolas sin cobertura de internet. Los datos se guardan de forma segura en la tablet (SQLite) y se sincronizan automáticamente al detectar conexión.
* **Registro Ágil de Acopio:** Interfaz optimizada para el registro rápido de transacciones: selección de agricultor, producto, pesaje por saco y cálculo automático en el camión.
* **Manejo Multi-Agricultor:** Capacidad de consolidar la carga de múltiples proveedores en un solo vehículo o viaje.
* **Validación y Transparencia:** Captura de la firma digital (biométrica en pantalla) del agricultor en el momento de la entrega, validando la conformidad del peso y producto entregado. Implementar control de firma tipo `DrawingView`.

## 5. Alcance Funcional: Panel Administrativo Web (Blazor)
Plataforma para la gestión operativa en la nube por parte del TenantAdmin.
* **Gestión Centralizada:** Administración de maestros (Agricultores, Campos, Unidades de Transporte, Supervisores y Productos) filtrados estrictamente por su `TenantId`.
* **Trazabilidad y Reportes:** Monitoreo en tiempo real de las cargas recolectadas, inventario en tránsito y liquidaciones pendientes.

## 6. Integraciones Críticas (Backend API)

| Módulo | Descripción del Requerimiento |
| :--- | :--- |
| **Ticket Digital Inmediato (WhatsApp)** | Envío automatizado del ticket de recepción directamente al WhatsApp del agricultor. La API debe invocar un servicio de mensajería al sincronizar un acopio. |
| **Cumplimiento Normativo (SUNAT)** | **Importante:** El sistema AcopiGO solo debe estructurar y registrar la data. **NO** desarrollará el motor de envío a la SUNAT. El backend consolidará los datos para la Guía de Remisión Electrónica (GRE) y consumirá el servicio API interno preexistente para la firma y envío del XML a la SUNAT. |