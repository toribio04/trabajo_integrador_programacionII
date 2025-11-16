# 📚 Guía Completa: Cómo Ejecutar la API

## 🚀 Pasos para Ejecutar la API

### 1️⃣ **Abrir PowerShell o Terminal**
   - Presiona `Windows + X` y selecciona "Windows PowerShell" o "Terminal"
   - O busca "PowerShell" en el menú de inicio

### 2️⃣ **Navegar a la carpeta del proyecto**
   ```powershell
   cd "C:\Users\torib\OneDrive\Documentos\trabajointegrador_programacionII_cursor\ApiProductos"
   ```
   *(Ajusta la ruta según tu ubicación)*

### 3️⃣ **Verificar que .NET esté instalado**
   ```powershell
   dotnet --version
   ```
   Deberías ver algo como: `9.0.306`

### 4️⃣ **Restaurar las dependencias (solo la primera vez)**
   ```powershell
   dotnet restore
   ```

### 5️⃣ **Compilar el proyecto**
   ```powershell
   dotnet build
   ```
   Deberías ver: `Compilación realizada correctamente`

### 6️⃣ **Ejecutar la API**
   ```powershell
   dotnet run
   ```

### 7️⃣ **Verificar que funciona**
   Deberías ver mensajes como:
   ```
   info: Microsoft.Hosting.Lifetime[14]
         Now listening on: http://localhost:5069
         Application started. Press Ctrl+C to shut down.
   ```

---

## ✅ Verificar que la API Funciona

### Opción 1: Usar Swagger (Recomendado)
1. Abre tu navegador
2. Ve a: `http://localhost:5069/swagger`
3. Deberías ver la interfaz de Swagger con todos los endpoints

### Opción 2: Probar el endpoint directamente
1. Abre tu navegador
2. Ve a: `http://localhost:5069/api/productos`
3. Deberías ver una lista de productos en formato JSON

### Opción 3: Usar PowerShell
   ```powershell
   Invoke-RestMethod -Uri "http://localhost:5069/api/productos" -Method Get
   ```

---

## ⚠️ Antes de Ejecutar - Verificaciones Importantes

### ✅ 1. MySQL debe estar corriendo
   - Abre MySQL Workbench
   - Verifica que puedas conectarte a tu servidor MySQL

### ✅ 2. La base de datos debe existir
   - Ejecuta el script `script_crear_tabla.sql` en MySQL Workbench
   - O crea manualmente la base de datos: `carta_digital_productos_programacionII`

### ✅ 3. Verificar la conexión en appsettings.json
   - Abre `ApiProductos/appsettings.json`
   - Verifica:
     - **Server**: `localhost` (o la IP de tu MySQL)
     - **Database**: `carta_digital_productos_programacionII`
     - **User ID**: `root` (o tu usuario)
     - **Password**: `1234` (o tu contraseña)
     - **Port**: `3306` (puerto por defecto de MySQL)

---

## 🔧 Solución de Problemas Comunes

### ❌ Error: "No se puede conectar al servidor MySQL"
   **Solución:**
   1. Verifica que MySQL esté corriendo
   2. Verifica usuario y contraseña en `appsettings.json`
   3. Verifica que el puerto 3306 esté abierto

### ❌ Error: "Unknown database 'carta_digital_productos_programacionII'"
   **Solución:**
   1. Ejecuta el script `script_crear_tabla.sql` en MySQL Workbench
   2. O crea la base de datos manualmente:
      ```sql
      CREATE DATABASE carta_digital_productos_programacionII;
      ```

### ❌ Error: "Table 'producto' doesn't exist"
   **Solución:**
   1. Ejecuta el script `script_crear_tabla.sql` completo
   2. Verifica que la tabla se haya creado correctamente

### ❌ Error: "Access denied for user"
   **Solución:**
   1. Verifica el usuario y contraseña en `appsettings.json`
   2. Asegúrate de que el usuario tenga permisos en la base de datos

---

## 🧪 Probar los Endpoints

Una vez que la API esté corriendo, puedes probar:

### GET - Listar todos los productos
```powershell
Invoke-RestMethod -Uri "http://localhost:5069/api/productos" -Method Get
```

### GET - Obtener un producto por ID
```powershell
Invoke-RestMethod -Uri "http://localhost:5069/api/productos/1" -Method Get
```

### POST - Crear un producto
```powershell
$body = @{
    nombre = "Hamburguesa Especial"
    precio = 1800.00
    categoria = "Comidas"
    stock = 25
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5069/api/productos" -Method Post -Body $body -ContentType "application/json"
```

### PUT - Actualizar un producto
```powershell
$body = @{
    nombre = "Hamburguesa Especial Actualizada"
    precio = 2000.00
    categoria = "Comidas"
    stock = 30
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5069/api/productos/1" -Method Put -Body $body -ContentType "application/json"
```

### DELETE - Eliminar un producto
```powershell
Invoke-RestMethod -Uri "http://localhost:5069/api/productos/1" -Method Delete
```

---

## 🛑 Detener la API

Para detener la API cuando esté corriendo:
- Presiona `Ctrl + C` en la terminal donde está ejecutándose

---

## 📝 Notas Importantes

- La API corre en: `http://localhost:5069`
- Swagger UI está disponible en: `http://localhost:5069/swagger`
- CORS está configurado para permitir conexiones desde Angular en `http://localhost:4200`
- Para usar la API desde Angular, usa la URL base: `http://localhost:5069/api/productos`






















