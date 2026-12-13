# Portal de Videojuegos – Práctica 4: catálogo con interfaz natural y componentes

Aplicación WPF (.NET 10) con:

- **Login contra MySQL** (tabla `Usuarios`, contraseñas guardadas como hash SHA-256).
- **Componente `TarjetaJuego`** en la biblioteca de controles `Catalogo.Componentes`: propiedades con valores por defecto, atributos `Category("Juego")` y `Description`, y los eventos `AgregadoAlCarrito` (con `CarritoEventArgs`) y `VerDetalle`.
- **Catálogo**: la Home lee la tabla `Juegos` y crea una tarjeta por juego en un `WrapPanel`. Incluye filtro por plataforma y botón Recargar.
- **Carrito**: contador y total en la Home, y ventana Carrito para quitar juegos o vaciarlo.
- **Interfaz natural por voz** (`System.Speech`, es-ES), con respuesta hablada. Órdenes: «siguiente», «anterior», «añadir al carrito», «ver carrito», «cerrar carrito», «vaciar carrito», «buscar PC / Xbox / Switch / play», «mostrar todos», «recargar». Si se dice algo que no es una orden, muestra «Interacción no reconocida».

## Cómo ejecutarla

1. Arranca MySQL en XAMPP y ejecuta el script:
   `mysql -u root --default-character-set=utf8mb4 < database.sql`
2. Si tu usuario `root` tiene contraseña, ponla en `Portalvideojuegos1/Datos/Db.cs`.
3. Abre `Portalvideojuegos1.slnx` en Visual Studio y pulsa Iniciar.
4. Usuarios de prueba: `admin / 1234`, `uriel / admin2026`, `gamer / juego123`.

Las carátulas se leen de la carpeta `Caratulas` (que se copia junto al .exe). Si un juego no tiene imagen, la tarjeta muestra una carátula genérica con su título.

**Modo de pruebas:** `Portalvideojuegos1.exe --simular-voz <carpeta>` dice con voz sintetizada cada frase que se escriba en `<carpeta>\frase.txt` y envía ese audio al reconocedor en lugar del micrófono. Se ha usado para las evidencias automatizadas.

## Evidencias

La carpeta `Evidencias/` contiene las capturas del Plan de Pruebas (TC 01 a TC 11) y el vídeo `Video_interfaz_voz.mp4`.
