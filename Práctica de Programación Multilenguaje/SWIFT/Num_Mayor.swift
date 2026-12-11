print("Escribe un numero:")
var numero = Int(readLine()!)!

var mayor = numero

for _ in 2...5 {

    print("Escribe un numero:")
    numero = Int(readLine()!)!

    if numero > mayor {
        mayor = numero
    }

}

print("Numero mayor =", mayor)