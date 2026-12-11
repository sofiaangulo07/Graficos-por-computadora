puts "Escribe una palabra:"
palabra = gets.chomp

resultado = ""
i = palabra.length - 1

while i >= 0

    resultado = resultado + palabra[i]

    i = i - 1

end

puts "Palabra invertida: #{resultado}"