"""Ejercicio 8: Conversor de temperatura (°C → °F y °K)
El usuario ingresa una temperatura en Celsius. Convertirla a Fahrenheit y a Kelvin.
Fórmulas:
Fahrenheit: F = C × (9.0/5) + 32
Kelvin: K = C + 273.15
¡Ojo en C#! 9/5 = 1 (entero). Usa 9.0/5 para obtener 1.8."""

# solicitar datos
C=float(input("Ingrese la temperatura en Celsius: "))
#procesos
F=C*(9.0/5)+32
K=C+273.15
#mostrar
print(f"En Fahrenheit : {F}")
print(f"En Kelvin es : {K}")
