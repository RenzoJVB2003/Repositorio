"""Ejercicio 3: Distancia entre dos puntos en el plano
La distancia entre los puntos (x1, y1) y (x2, y2) se calcula con el teorema de Pitágoras:
En código: Math.Sqrt( Math.Pow(x2-x1, 2) + Math.Pow(y2-y1, 2) )"""
#solicitar datos
import math
x1=int(input("Ingrese x1: "))
y1=int(input("Ingrese y1: "))
x2=int(input("Ingrese x2: "))
y2=int(input("Ingrese y2: "))
#procesos
Distancia=math.sqrt(math.pow(x2-x1, 2)+math.pow(y2-y1, 2))
print(f"La distancia entre ({x1},{y1}) y ({x2},{y2}) es: {Distancia:.2f}")
