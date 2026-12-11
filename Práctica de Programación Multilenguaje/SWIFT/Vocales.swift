print("Escribe una palabra:")
var palabra = readLine()!

var cantidad = 0

for letra in palabra {

    if letra == "a" {
        cantidad = cantidad + 1
    }

    if letra == "e" {
        cantidad = cantidad + 1
    }

    if letra == "i" {
        cantidad = cantidad + 1
    }

    if letra == "o" {
        cantidad = cantidad + 1
    }

    if letra == "u" {
        cantidad = cantidad + 1
    }

}

print("Vocales:", cantidad)