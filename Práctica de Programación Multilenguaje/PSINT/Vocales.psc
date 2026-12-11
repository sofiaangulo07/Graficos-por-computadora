Algoritmo Vocales
	
    Definir palabra, letra Como Cadena
    Definir i, vocal Como Entero
	
    vocal = 0
	
    Escribir "Escribe una palabra"
    Leer palabra
	
    Para i = 0 Hasta Longitud(palabra) Hacer
		
        letra = Subcadena(palabra, i, i)
		
        Si letra = "a" Entonces
            vocal = vocal + 1
        FinSi
		
        Si letra = "e" Entonces
            vocal = vocal + 1
        FinSi
		
        Si letra = "i" Entonces
            vocal = vocal + 1
        FinSi
		
        Si letra = "o" Entonces
            vocal = vocal + 1
        FinSi
		
        Si letra = "u" Entonces
            vocal = vocal + 1
        FinSi
		
    FinPara
	
    Escribir "Numero de vocales: ", vocal
	
FinAlgoritmo