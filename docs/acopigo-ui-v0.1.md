# AcopiGO — integración UX/UI v0.1
Fecha: 26/12/2026. Identidad A2 v1.0 y prototipo visual v0.1 aprobados por Pedro Fung.
## Alcance
- Web Blazor: identidad, estados y tipografía local, modo claro predeterminado y oscuro opcional, navegación adaptable, login, panel, estilos compartidos con catálogos/trazabilidad. Etiquetas del panel ajustadas a los datos realmente calculados: sin asumir que son del día ni liquidaciones pendientes. 
- MAUI: los cuatro formularios actuales conservan eventos y nombres; temas por tokens, tipografías, imágenes e iconos A2. Se retiran prellenados de usuario/contraseña del formulario, sin cambiar autenticación. El tema se conserva mientras corre la app; sin persistencia tras reinicio.
- No cambia API, contratos, almacenamiento, base de datos, permisos, cálculos de pesaje, sincronización, firma ni rutas. No se agregan datos simulados.
## Validación antes de fusionar
- Compilar Web y MAUI con .NET 10 y workloads correspondientes. Esta instalación no dispone de SDK .NET; validación estática, no funcional.
- Web: verificar acceso con roles reales, menú a 360/768/1440 px, tema claro/oscuro, catálogos CRUD, trazabilidad y reportes reales. Revisar todos los estados de error/espera.
- Móvil: verificar en tablet y teléfono (Android): acceso, modo, teclado, selección de catálogos, entrada de peso, tara, firma, guardado local, sincronización offline/online, cierre de sesión. Revisar aspecto de icono adaptativo y splash.
- Pendiente: auditoría de requisitos operativos y seguridad, exactitud y ventana temporal de KPIs, persistencia de tema, accesibilidad con dispositivos reales. Nunca fusionar hasta validar y aprobar.
## Licencias
Inter y Montserrat distribuidas localmente con sus licencias OFL en docs/licenses. Los SVG de marca proceden del kit aprobado, sin redibujar geometría.
