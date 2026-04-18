#Ejercicio 1: Suma y promedio de las 4 notas de un curso
#Un estudiante tiene 4 notas en un curso.
#El programa calcula su suma y promedio final.

#solicitar notas
nota1=int(input("Ingrese Nota nummero 1: "))
nota2=int(input("Ingrese Nota nummero 2: "))
nota3=int(input("Ingrese Nota nummero 3: "))
nota4=int(input("Ingrese Nota nummero 4: "))
#procesos
suma=nota1+nota2+nota3+nota4
promedio=suma/4
#mostrar
print("La suma de notas es: ",suma)
print("El promedio de las notas es: ",promedio)
