print("Escribe una palabra:")
var palabra = readLine()!

var resultado = ""

for letra in palabra {
    resultado = String(letra) + resultado
}

print("Palabra invertida:", resultado)