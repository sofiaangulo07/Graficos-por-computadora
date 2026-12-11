Algoritmo Primo
	
    Definir numero, i, resultado Como Entero
	
    Escribir "Ingresa un numero:"
    Leer numero
	
    resultado = 0
	
    Para i = 1 Hasta numero Hacer
		
        Si numero MOD i = 0 Entonces
            resultado = resultado + 1
        FinSi
		
    FinPara
	
    Si resultado = 2 Entonces
        Escribir numero, " es primo"
    SiNo
        Escribir numero, " no es primo"
    FinSi
	
FinAlgoritmo