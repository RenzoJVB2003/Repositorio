"""Ejercicio 6: Pago Total por Alquiler de una Casa
Una inmobiliaria calcula el alquiler mensual según los precios unitarios:
• S/.30.00 por cada habitación
• S/.10.00 por cada baño
• S/.15.00 por cada patio
El usuario ingresa las cantidades de cada uno. Mostrar el total mensual.
Pista: total = (habitaciones × 30) + (baños × 10) + (patios × 15)"""

#solicitar datos
habitaciones=int(input("Ingrese el numero de habitaciones: "))
baños=int(input("Ingrese el numero de baños: "))
patios=int(input("Ingrese el numero de patios: "))
#procesos 
total_mensual=(habitaciones*30)+(baños*10)+(patios*15)
#mostrar 
print(f"El total mensual a pagar es de : S/ {total_mensual}")
