Imports System

Module Program
    Class SortedDeck
        Private intCurrentSuit As Integer
        Private intCurrentValue As Integer

        Private blnHeeftKaarten As Boolean 'Dit ga ik gebruiken voor het einde van het deck weer te geven'

        Public Sub New()
            Me.intCurrentSuit = 0
            Me.intCurrentValue = 0
            Me.blnHeeftKaarten = True
        End Sub

        Private Sub IncrementCard()
            If intCurrentValue >= 12 Then 'Als het gelijk aan 12, of door een of andere reden groter is dan 12 dan moet hij naar een nieuwe suit gaan en de index op 0 zetten'
                intCurrentValue = 0

                If intCurrentSuit >= 3 Then
                    blnHeeftKaarten = False 'Alle kaarten zijn op'
                Else
                    intCurrentSuit = intCurrentSuit + 1
                End If
            Else
                intCurrentValue = intCurrentValue + 1
            End If

        End Sub

        Public Sub ShowNextCard()
            If blnHeeftKaarten Then
                Dim suits As String() = {"Harten", "Ruiten", "Schoppen", "Klaveren"}
                Dim value As String() = {"2", "3", "4", "5", "6", "7", "8", "9", "10", "Boer", "Dame", "Heer", "Aas"}

                Console.WriteLine(value(intCurrentValue) & " van " & suits(intCurrentSuit))
            Else
                Console.WriteLine("Geen kaarten meer in het deck!")
            End If
            Me.IncrementCard()
        End Sub
    End Class
    Sub Main(args As String())
        Dim objMyDeck As New SortedDeck()

        Console.WriteLine("De getrokken kaarten zijn: ")

        For i As Integer = 1 To 77
            objMyDeck.ShowNextCard()
        Next
    End Sub
End Module
