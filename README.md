#  CRUD en C# con Login y Gestión de Compras

##  Descripción

Aplicación de escritorio desarrollada en C# con Windows Forms que implementa un sistema de autenticación de usuarios y gestión de compras.

Incluye registro, login con contraseña encriptada y un CRUD completo de compras asociado a usuarios.

---

##  Funcionalidades

###  Autenticación

* Registro de usuarios
* Inicio de sesión validado contra base de datos
* Contraseñas encriptadas usando SHA1
* Validación de credenciales

###  Gestión de Usuarios

* Registro de nuevos usuarios
* Asociación de compras a usuarios existentes

###  Gestión de Compras (CRUD)

* Crear compras
* Listar compras
* Actualizar compras
* Eliminar compras

###  Interfaz

* Windows Forms
* Uso de DataGridView
* Formularios separados:

  * Login (`Form1`)
  * Compras (`Form2`)
  * Registro (`Form3`)

---

##  Tecnologías Utilizadas

* C#
* .NET (Windows Forms)
* ADO.NET (TableAdapters)
* SQL Server
* DataSet tipado (`dsCrud`)

---

##  Seguridad

* Contraseñas encriptadas con SHA1:

```csharp id="enc123"
string Encriptar(string texto)
{
    return Convert.ToBase64String(
        System.Security.Cryptography.SHA1.Create()
        .ComputeHash(System.Text.Encoding.UTF8.GetBytes(texto))
    );
}
```

---


##  Flujo de Uso

1. El usuario se registra
2. Su contraseña se guarda encriptada
3. Inicia sesión
4. Accede al sistema de compras
5. Puede:

   * Agregar compras
   * Editarlas
   * Eliminarlas

---

##  Validaciones

* No permite login con datos incorrectos
* Campos obligatorios en registro
* Validación de selección antes de eliminar o actualizar

---


##  Mejoras Futuras

* Usar `SHA256` o `bcrypt` (SHA1 es obsoleto)
* Implementar roles (admin / usuario)
* Mejorar UI
* Validaciones más robustas

---

##  Vista General

Aplicación de escritorio enfocada en:

* Lógica de programación
* CRUD completo
* Manejo de base de datos
* Autenticación de usuarios

---

## ✍️ Autor
Juan Jose Velasquez Galvis

Proyecto desarrollado como práctica de C# y bases de datos.

