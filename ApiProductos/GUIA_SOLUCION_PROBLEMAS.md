# 🔧 Guía de Solución de Problemas

## ✅ Pasos para Verificar que Todo Funciona

### 1️⃣ **Verificar MySQL está corriendo**
```powershell
# En PowerShell, verifica si MySQL está corriendo
Get-Service | Where-Object {$_.Name -like "*mysql*"}
```

O simplemente abre **MySQL Workbench** y verifica que puedas conectarte.

### 2️⃣ **Crear la Base de Datos**
1. Abre **MySQL Workbench**
2. Conéctate a tu servidor MySQL
3. Abre el archivo `script_crear_tabla.sql` (está en la raíz del proyecto)
4. Ejecuta todo el script (presiona el botón de ejecutar o `Ctrl+Shift+Enter`)
5. Verifica que la base de datos `carta_digital_productos_programacionII` se haya creado
6. Verifica que la tabla `producto` exista y tenga datos

### 3️⃣ **Verificar la Configuración**
Abre `appsettings.json` y verifica:
- **Server**: `localhost` (o la IP de tu MySQL)
- **Port**: `3306`
- **Database**: `carta_digital_productos_programacionII`
- **Uid**: `root` (o tu usuario)
- **Pwd**: `1234` (o tu contraseña)

### 4️⃣ **Ejecutar la API**
```powershell
# Navega a la carpeta ApiProductos
cd ApiProductos

# Ejecuta la API
dotnet run
```

Deberías ver:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5069
      Application started. Press Ctrl+C to shut down.
```

### 5️⃣ **Probar los Endpoints**

#### A) Endpoint de Prueba (Health Check)
Abre en tu navegador:
```
http://localhost:5069/
```
Deberías ver un JSON con información de la API.

#### B) Probar Conexión a MySQL
```
http://localhost:5069/api/productos/test
```
Deberías ver: `{"message":"Conexión a la base de datos exitosa","conexion":true}`

#### C) Swagger UI
```
http://localhost:5069/swagger
```
O simplemente:
```
http://localhost:5069
```
Deberías ver la interfaz de Swagger.

#### D) Listar Productos
```
http://localhost:5069/api/productos
```
Deberías ver una lista de productos en formato JSON.

---

## ❌ Problemas Comunes y Soluciones

### Error: "No se puede acceder al sitio"

**Causas posibles:**
1. La API no está corriendo
2. Estás usando la URL incorrecta
3. Hay un error en el código que impide que inicie

**Solución:**
1. Verifica que la API esté corriendo (deberías ver mensajes en la terminal)
2. Asegúrate de usar: `http://localhost:5069` (no `https://`)
3. Revisa los errores en la terminal donde ejecutaste `dotnet run`

---

### Error: "No se ha podido encontrar un proyecto para ejecutar"

**Causa:** Estás ejecutando `dotnet run` desde la carpeta incorrecta.

**Solución:**
```powershell
# Asegúrate de estar en la carpeta ApiProductos
cd ApiProductos
dotnet run
```

O desde la carpeta raíz:
```powershell
dotnet run --project ApiProductos/ApiProductos.csproj
```

---

### Error: "No se encontró la cadena de conexión"

**Causa:** El archivo `appsettings.json` no tiene la configuración correcta.

**Solución:**
1. Verifica que `appsettings.json` tenga la sección `ConnectionStrings`
2. Verifica que el nombre sea exactamente `DefaultConnection`
3. Verifica que la cadena de conexión esté completa

---

### Error: "Unknown database 'carta_digital_productos_programacionII'"

**Causa:** La base de datos no existe en MySQL.

**Solución:**
1. Abre MySQL Workbench
2. Ejecuta el script `script_crear_tabla.sql`
3. O crea la base de datos manualmente:
   ```sql
   CREATE DATABASE carta_digital_productos_programacionII;
   ```

---

### Error: "Table 'producto' doesn't exist"

**Causa:** La tabla no existe en la base de datos.

**Solución:**
1. Ejecuta el script `script_crear_tabla.sql` completo
2. O crea la tabla manualmente:
   ```sql
   USE carta_digital_productos_programacionII;
   CREATE TABLE producto (
       id INT AUTO_INCREMENT PRIMARY KEY,
       nombre VARCHAR(255) NOT NULL,
       precio DECIMAL(10, 2) NOT NULL,
       categoria VARCHAR(100),
       stock INT NOT NULL DEFAULT 0
   );
   ```

---

### Error: "Access denied for user 'root'@'localhost'"

**Causa:** Usuario o contraseña incorrectos.

**Solución:**
1. Verifica el usuario y contraseña en `appsettings.json`
2. Verifica que el usuario tenga permisos en la base de datos
3. Prueba conectarte con MySQL Workbench usando las mismas credenciales

---

### Error: "Cannot connect to MySQL server"

**Causa:** MySQL no está corriendo o el puerto está bloqueado.

**Solución:**
1. Verifica que MySQL esté corriendo
2. Verifica que el puerto 3306 esté abierto
3. Verifica que el firewall no esté bloqueando la conexión
4. Prueba conectarte con MySQL Workbench

---

### La API inicia pero no responde

**Causa:** Puede haber un error en el código o en la conexión a la base de datos.

**Solución:**
1. Revisa los mensajes de error en la terminal
2. Prueba el endpoint de test: `http://localhost:5069/api/productos/test`
3. Verifica los logs de la aplicación

---

## 🧪 Comandos de Prueba en PowerShell

### Probar que la API responde
```powershell
Invoke-RestMethod -Uri "http://localhost:5069/" -Method Get
```

### Probar conexión a MySQL
```powershell
Invoke-RestMethod -Uri "http://localhost:5069/api/productos/test" -Method Get
```

### Listar productos
```powershell
Invoke-RestMethod -Uri "http://localhost:5069/api/productos" -Method Get
```

### Crear un producto
```powershell
$body = @{
    nombre = "Producto de Prueba"
    precio = 1000.50
    categoria = "Test"
    stock = 10
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5069/api/productos" -Method Post -Body $body -ContentType "application/json"
```

---

## 📋 Checklist Final

Antes de reportar un problema, verifica:

- [ ] MySQL está corriendo
- [ ] La base de datos `carta_digital_productos_programacionII` existe
- [ ] La tabla `producto` existe y tiene datos
- [ ] El archivo `appsettings.json` tiene la configuración correcta
- [ ] Estás ejecutando `dotnet run` desde la carpeta `ApiProductos`
- [ ] La API muestra mensajes de inicio sin errores
- [ ] Estás usando `http://localhost:5069` (no `https://`)
- [ ] El puerto 5069 no está siendo usado por otra aplicación

---

## 🆘 Si Nada Funciona

1. **Detén la API** (Ctrl+C en la terminal)
2. **Limpia y reconstruye el proyecto:**
   ```powershell
   cd ApiProductos
   dotnet clean
   dotnet build
   dotnet run
   ```
3. **Verifica los logs** en la terminal para ver errores específicos
4. **Prueba el endpoint de test** primero: `http://localhost:5069/api/productos/test`





















