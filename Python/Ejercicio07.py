"""Ejercicio 7: Factura de consumo eléctrico con IGV
Una distribuidora cobra: cargo fijo mensual S/.5.00 + S/.0.55 por kWh consumido. Al
subtotal se le aplica el IGV (18%).
El usuario ingresa los kWh consumidos. Mostrar subtotal, IGV y total.
Pista: subtotal = 5.00 + (kwh × 0.55) | igv = subtotal × 0.18 | total = subtotal + igv"""
# solicitar datos
kwh=float(input("Ingrese los kWh consumidos: "))

#procesos
subtotal=5.00+(kwh*0.55)
igv=subtotal*0.18
total= subtotal+igv
#mostrar
print(f"El sub total es: S/ {subtotal:.2f}")
print(f"EL igv aumentado es : S/ {igv:.2f}")
print(f"El monto total a pagar: S/{total:.2f}")