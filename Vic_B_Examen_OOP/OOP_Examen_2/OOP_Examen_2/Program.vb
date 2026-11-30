Imports System

Module Program

    Class Organisme
        Protected strNaam As String
        Protected intLeeftijd As Integer 'In aantal dagen'

        Public Sub New(strNaam As String, intLeeftijd As Integer)
            Me.strNaam = strNaam
            Me.intLeeftijd = intLeeftijd
        End Sub
        Public Overridable Sub Groei() 'Gaan we later overriden'

        End Sub
    End Class

    Class Plant
        Inherits Organisme

        Protected dblHoogte As Double

        Public Sub New(strNaam As String, intLeeftijd As Integer, dblHoogte As Double)
            MyBase.New(strNaam, intLeeftijd)
            Me.dblHoogte = dblHoogte
        End Sub

        Public Overrides Sub Groei()
            dblHoogte = dblHoogte + 0.001
            Console.WriteLine(strNaam & " is gegroeid, het is nu: " & dblHoogte & " meter hoog.")
        End Sub
        Public Overridable Sub FotoSynthese()
            If intLeeftijd < 30 Then 'hier checken we hoe we de leeftijd gaan geven'
                Console.WriteLine("Plant is zo oud (in dagen): " & intLeeftijd)
            ElseIf intLeeftijd < 365 Then
                Console.WriteLine("Plant is zo oud (in weken): " & Int(intLeeftijd / 7)) 'Int conversion zodat we op een int blijven en niet naar een double gaan'
            Else
                Console.WriteLine("Plant is zo oud (in jaren): " & Int(intLeeftijd / 365)) 'Int conversion zodat we op een int blijven en niet naar een double gaan'
            End If
            Console.WriteLine(strNaam & " is bezig met fotosynthese!")
        End Sub
    End Class

    Class Boom
        Inherits Plant

        Private strType As String

        Public Sub New(strNaam As String, intLeeftijd As Integer, dblHoogte As Double, strType As String)
            MyBase.New(strNaam, intLeeftijd, dblHoogte)
            Me.strType = strType
        End Sub

        Public Overrides Sub Groei()
            dblHoogte = dblHoogte + 0.002
            Console.WriteLine(strNaam & " is gegroeid met type blad: " & strType)
            Console.WriteLine("De nieuwe hoogte van de boom is: " & dblHoogte & " meter.")
        End Sub

        Public Overrides Sub FotoSynthese()
            If intLeeftijd < 30 Then 'hier checken we hoe we de leeftijd gaan geven'
                Console.WriteLine("Boom is zo oud (in dagen): " & intLeeftijd)
            ElseIf intLeeftijd < 365 Then
                Console.WriteLine("Boom is zo oud (in weken): " & Int(intLeeftijd / 7)) 'Int conversion zodat we op een int blijven en niet naar een double gaan'
            Else
                Console.WriteLine("Boom is zo oud (in jaren): " & Int(intLeeftijd / 365)) 'Int conversion zodat we op een int blijven en niet naar een double gaan'
            End If
            Console.WriteLine(strNaam & " is bezig met fotosynthese!")
        End Sub
    End Class

    Class Dier
        Inherits Organisme

        Protected strGeluid As String

        Public Sub New(strNaam As String, intLeeftijd As Integer, strGeluid As String)
            MyBase.New(strNaam, intLeeftijd)
            Me.strGeluid = strGeluid
        End Sub

        Public Overrides Sub Groei()
            Console.WriteLine(strNaam & " is gegroeid, op een unieke dierlijke manier.")
            If intLeeftijd < 30 Then 'hier checken we hoe we de leeftijd gaan geven'
                Console.WriteLine("Dier is zo oud (in dagen): " & intLeeftijd)
            ElseIf intLeeftijd < 365 Then
                Console.WriteLine("Dier is zo oud (in weken): " & Int(intLeeftijd / 7)) 'Int conversion zodat we op een int blijven en niet naar een double gaan'
            Else
                Console.WriteLine("Dier is zo oud (in jaren): " & Int(intLeeftijd / 365)) 'Int conversion zodat we op een int blijven en niet naar een double gaan'
            End If
        End Sub

        Public Overridable Sub MaakGeluid()
            Console.WriteLine("zingt: " & strGeluid)
        End Sub
    End Class

    Class Vogel
        Inherits Dier

        Private intSpanwijdte As Integer

        Public Sub New(strNaam As String, intLeeftijd As Integer, strGeluid As String, intSpanwijdte As Integer)
            MyBase.New(strNaam, intLeeftijd, strGeluid)
            Me.intSpanwijdte = intSpanwijdte
        End Sub

        Public Overrides Sub Groei()
            MyBase.Groei() 'Gebruiken dier groei maar we roepen het op via de klasse Vogel'
        End Sub

        Public Overrides Sub MaakGeluid()
            Console.Write(strNaam & " met vleugelspanwijdte: " & intSpanwijdte & " meter ") 'Write zodat het op de zelfde lijn blijft zoals op het voorbeeld'
            MyBase.MaakGeluid()
        End Sub
    End Class
    Sub Main(args As String())
        Dim objBlauweKorenbloem As New Plant("Blauwe korenbloem", 36.5, 0.05 / 100)

        Dim objEik As New Boom("Eik", 18250, 15, "Eivormig")

        Dim objAdelaar As New Vogel("Zeearend", 1825, "Krijs", 2)

        objEik.Groei()
        objEik.FotoSynthese()
        Console.WriteLine("---")

        objBlauweKorenbloem.Groei()
        objBlauweKorenbloem.FotoSynthese()
        Console.WriteLine("---")

        objAdelaar.Groei()
        objAdelaar.MaakGeluid()
        Console.WriteLine("---")
    End Sub
End Module
