Algoritmo Invertir
	
    Definir palabra, resultado Como Cadena
    Definir i Como Entero
	
    Escribir "Escribe una palabra:"
    Leer palabra
	
    resultado = ""
    i = Longitud(palabra)
	
    Mientras i >= 1 Hacer
		
        resultado = resultado + Subcadena(palabra, i, i)
		
        i = i - 1
		
    FinMientras
	
    Escribir "Palabra invertida: ",resultado
	
FinAlgoritmo