"""Ejercicio 4: Área y perímetro de un círculo
Dado el radio de un círculo, calcula su área y su perímetro (circunferencia). Usa la
constante p que el lenguaje ya tiene definida.
Fórmulas:
• Área = π × r²
• Perímetro = 2 × π × r"""

import math 
#solicitar datos 
radio=float(input("Ingrese el radio del circulo: "))
#procesos 
area=math.pi*math.pow(radio,2)
perimetro=2*math.pi*radio
#mostrar
print(f"El area es de : {area:.2f}")
print(f"El perimetro es de : {perimetro:.2f}")
