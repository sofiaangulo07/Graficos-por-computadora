puts "Escribe una palabra:"
palabra = gets.chomp

cantidad = 0

for letra in palabra.chars

    if letra == "a"
        cantidad = cantidad + 1
    end

    if letra == "e"
        cantidad = cantidad + 1
    end

    if letra == "i"
        cantidad = cantidad + 1
    end

    if letra == "o"
        cantidad = cantidad + 1
    end

    if letra == "u"
        cantidad = cantidad + 1
    end

end

puts "Vocales: #{cantidad}"