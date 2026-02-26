# Métodos de Búsqueda - C#

## Descripción
Programa en C# que implementa y compara dos métodos de búsqueda:
- **Búsqueda Secuencial (Lineal)**
- **Búsqueda Binaria**

## Archivos del Proyecto

| Archivo | Descripción |
|---|---|
| `Program.cs` | Código fuente principal con ambos algoritmos |
| `MetodosBusqueda.csproj` | Archivo de configuración del proyecto .NET |
| `pseudocodigo.txt` | Pseudocódigo detallado de ambos algoritmos |

## Cómo ejecutar

### Requisitos
- .NET SDK 6.0 o superior

### Pasos
```bash
# Clonar el repositorio
git clone <url-del-repositorio>
cd MetodosBusqueda

# Compilar y ejecutar
dotnet run
```

## Funcionamiento

El programa:
1. Muestra un arreglo de prueba ordenado
2. Solicita al usuario un número a buscar
3. Ejecuta la **Búsqueda Secuencial** y muestra el resultado y tiempo
4. Ejecuta la **Búsqueda Binaria** y muestra el resultado y tiempo
5. Presenta una comparación de eficiencia entre ambos métodos

## Conclusión

La **Búsqueda Binaria** es más eficiente (`O(log n)`) que la **Búsqueda Secuencial** (`O(n)`) cuando el arreglo está ordenado. Para un arreglo de 1,000,000 elementos, la búsqueda binaria necesita solo ~20 comparaciones mientras que la secuencial puede necesitar hasta 1,000,000.
