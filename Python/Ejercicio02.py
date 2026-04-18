"""Ejercicio 2: Precio y Cantidad de Productos
Una tienda cobra el precio por la cantidad de productos y luego aplica el IGV del 18%. El
programa calcula el subtotal, el monto del IGV y el total final. Observa cómo se encadenan
las variables intermedias."""

#Ingreso Precio producto y cantidad 
precio_producto=float(input("Ingrese el precio del producto : S/ "))
cantidad=int(input("Ingrese la cantidad de producto: "))
#procesos
subtotal=precio_producto*cantidad
igv=subtotal*0.18
total_final=subtotal+igv
#mostrar
print(f"Precio sub total sin igv es de : S/ {subtotal:.2f}")
print(f"Igv añadido(18%) = S/ {igv:.2f}")
print(f"Precio final a pagar es : S/ {total_final:.2f}")