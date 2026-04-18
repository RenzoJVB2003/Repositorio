"""Ejercicio 5: Redondeo de precios: Ceiling, Floor y truncado
Una plataforma de pagos necesita aplicar diferentes tipos de redondeo. Dada una
cantidad de soles con decimales, muestra los tres tipos. Completa únicamente las
llamadas a las funciones matemáticas."""

import math 
#solicitar datos
cantidad=float(input("Ingrese la cantidad en soles: "))
#procesos 
ceiling=math.ceil(cantidad)
floor=math.floor(cantidad)
Truncado=math.trunc(cantidad)
#mostrar
print(f"Redondeo hacia arriba: {ceiling}")
print(f"Redondeo hacia abajo: {floor}")
print(f"Eliminacion de decimal sin redondear: {Truncado}")