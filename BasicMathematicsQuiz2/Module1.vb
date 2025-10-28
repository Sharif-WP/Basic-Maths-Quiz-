Imports System
Imports System.Collections.Generic
Imports System.IO

Module Module1
    ' Quiz data
    Private currentQuestionIndex As Integer = 0
    Private totalQuestions As Integer = 0
    Private attempts As Integer = 0
    Private correctAnswers As Integer = 0
    Private failedQuestions As Integer = 0
    Private currentChances As Integer = 3
    Private currentQuestionAnswer As Double = 0
    Private random As New Random()
    Private quizStartTime As DateTime
    Private quizEndTime As DateTime

    Sub Main()
        While True
            ShowMainMenu()
            Dim choice As String = GetUserChoice()

            Select Case choice
                Case "1"
                    StartBasicQuiz("Addition")
                Case "2"
                    StartBasicQuiz("Subtraction")
                Case "3"
                    StartBasicQuiz("Division")
                Case "4"
                    StartBasicQuiz("Multiplication")
                Case "5"
                    StartAdvancedQuiz()
                Case "0"
                    ExitApplication()
                    Exit While
                Case Else
                    Console.WriteLine("Invalid choice. Please try again.")
                    Console.WriteLine()
            End Select
        End While
    End Sub

    Private Sub ShowMainMenu()
        Console.WriteLine("Basic Mathematics Quiz")
        Console.WriteLine("1. Addition")
        Console.WriteLine("2. Subtraction")
        Console.WriteLine("3. Division")
        Console.WriteLine("4. Multiplication")
        Console.WriteLine("5. Advanced Mathematics Quiz")
        Console.WriteLine("0. Exit")
        Console.Write("Pick a choice to start: ")
    End Sub

    Private Function GetUserChoice() As String
        Return Console.ReadLine()
    End Function

    Private Function GetNumberOfQuestions() As Integer
        Console.Write("Set the number of questions: ")
        Dim input As String = Console.ReadLine()
        Dim number As Integer

        While Not Integer.TryParse(input, number) OrElse number <= 0 OrElse number > 50
            Console.Write("Please enter a valid number (1-50): ")
            input = Console.ReadLine()
        End While

        Return number
    End Function

    Private Sub StartBasicQuiz(operation As String)
        Console.WriteLine()
        Console.WriteLine($"You selected {operation}.")
        totalQuestions = GetNumberOfQuestions()
        Console.WriteLine()

        currentQuestionIndex = 0
        attempts = 0
        correctAnswers = 0
        failedQuestions = 0
        quizStartTime = DateTime.Now

        For i As Integer = 1 To totalQuestions
            ShowNextBasicQuestion(operation, i)
        Next

        ShowStatistics()
    End Sub

    Private Sub StartAdvancedQuiz()
        Console.WriteLine()
        Console.WriteLine("You selected Advanced Mathematics Quiz.")
        totalQuestions = GetNumberOfQuestions()
        Console.WriteLine()

        currentQuestionIndex = 0
        attempts = 0
        correctAnswers = 0
        failedQuestions = 0
        quizStartTime = DateTime.Now

        For i As Integer = 1 To totalQuestions
            ShowNextAdvancedQuestion(i)
        Next

        ShowStatistics()
    End Sub

    Private Sub ShowNextBasicQuestion(operation As String, questionNumber As Integer)
        Dim num1, num2 As Integer
        Dim operatorSymbol As String = ""

        Select Case operation
            Case "Addition"
                num1 = random.Next(1, 50)
                num2 = random.Next(1, 50)
                currentQuestionAnswer = num1 + num2
                operatorSymbol = "+"

            Case "Subtraction"
                num1 = random.Next(1, 100)
                num2 = random.Next(1, num1)
                currentQuestionAnswer = num1 - num2
                operatorSymbol = "-"

            Case "Multiplication"
                num1 = random.Next(1, 12)
                num2 = random.Next(1, 12)
                currentQuestionAnswer = num1 * num2
                operatorSymbol = "×"

            Case "Division"
                num2 = random.Next(1, 12)
                num1 = num2 * random.Next(1, 12) ' Ensure divisible
                currentQuestionAnswer = num1 / num2
                operatorSymbol = "÷"
        End Select

        currentChances = 3
        AskQuestion($"(Question {questionNumber}): {num1} {operatorSymbol} {num2} = ")
    End Sub

    Private Sub ShowNextAdvancedQuestion(questionNumber As Integer)
        Dim question As String = ""
        currentQuestionAnswer = GenerateAdvancedQuestion(question)
        currentChances = 3
        AskQuestion($"(Question {questionNumber}): {question} = ")
    End Sub

    Private Function GenerateAdvancedQuestion(ByRef questionText As String) As Double
        ' Generate random advanced math expressions with multiple operations
        Dim numOperations As Integer = random.Next(2, 4) ' 2-3 operations
        Dim numbers As New List(Of Integer)()
        Dim operations As New List(Of String)()
        Dim operators As String() = {"+", "-", "×", "÷"}

        ' Generate random numbers
        For i As Integer = 0 To numOperations
            numbers.Add(random.Next(1, 20))
        Next

        ' Generate random operations
        For i As Integer = 0 To numOperations - 1
            operations.Add(operators(random.Next(0, operators.Length)))
        Next

        ' Build question string and calculate answer
        Dim currentResult As Double = numbers(0)
        questionText = numbers(0).ToString()

        For i As Integer = 0 To operations.Count - 1
            questionText &= " " & operations(i) & " " & numbers(i + 1)

            Select Case operations(i)
                Case "+"
                    currentResult += numbers(i + 1)
                Case "-"
                    currentResult -= numbers(i + 1)
                Case "×"
                    currentResult *= numbers(i + 1)
                Case "÷"
                    ' Ensure divisible for cleaner results
                    If numbers(i + 1) <> 0 Then
                        currentResult /= numbers(i + 1)
                    Else
                        currentResult /= 1 ' Avoid division by zero
                    End If
            End Select
        Next

        ' Apply order of operations (PEMDAS) - simple version
        currentResult = ApplyOrderOfOperations(numbers, operations)

        Return Math.Round(currentResult, 2)
    End Function

    Private Function ApplyOrderOfOperations(numbers As List(Of Integer), operations As List(Of String)) As Double
        ' Simple order of operations: multiplication and division first, then addition and subtraction
        Dim nums As New List(Of Double)(numbers.ConvertAll(Function(x) CDbl(x)))
        Dim ops As New List(Of String)(operations)

        ' First pass: multiplication and division
        Dim i As Integer = 0
        While i < ops.Count
            If ops(i) = "×" OrElse ops(i) = "÷" Then
                Dim result As Double = 0
                If ops(i) = "×" Then
                    result = nums(i) * nums(i + 1)
                Else
                    If nums(i + 1) <> 0 Then
                        result = nums(i) / nums(i + 1)
                    Else
                        result = nums(i) ' Avoid division by zero
                    End If
                End If

                nums(i) = result
                nums.RemoveAt(i + 1)
                ops.RemoveAt(i)
            Else
                i += 1
            End If
        End While

        ' Second pass: addition and subtraction
        Dim finalResult As Double = nums(0)
        For i = 0 To ops.Count - 1
            If ops(i) = "+" Then
                finalResult += nums(i + 1)
            ElseIf ops(i) = "-" Then
                finalResult -= nums(i + 1)
            End If
        Next

        Return finalResult
    End Function

    Private Sub AskQuestion(questionText As String)
        Console.Write(questionText)

        While currentChances > 0
            Dim userInput As String = Console.ReadLine()
            Dim userAnswer As Double

            If Double.TryParse(userInput, userAnswer) Then
                attempts += 1

                If Math.Abs(userAnswer - currentQuestionAnswer) < 0.1 Then
                    Console.WriteLine("The answer is correct.")
                    Console.WriteLine()
                    correctAnswers += 1
                    Exit While
                Else
                    currentChances -= 1
                    If currentChances > 0 Then
                        Console.WriteLine($"The answer is wrong. Try again. You have {currentChances} chances remaining.")
                        Console.Write(questionText)
                    Else
                        Console.WriteLine($"The answer is wrong. Try again. You have {currentChances} chances remaining.")
                        Console.WriteLine($"Correct answer is:")
                        Console.WriteLine($"{questionText} {currentQuestionAnswer}")
                        Console.WriteLine()
                        failedQuestions += 1
                    End If
                End If
            Else
                currentChances -= 1
                If currentChances > 0 Then
                    Console.WriteLine("Please enter a valid number. Try again.")
                    Console.Write(questionText)
                Else
                    Console.WriteLine("Please enter a valid number.")
                    Console.WriteLine($"Correct answer is:")
                    Console.WriteLine($"{questionText} {currentQuestionAnswer}")
                    Console.WriteLine()
                    failedQuestions += 1
                End If
            End If
        End While
    End Sub

    Private Sub ShowStatistics()
        quizEndTime = DateTime.Now

        Console.WriteLine("STATISTICS")
        Console.WriteLine("====================")
        Console.WriteLine($"Attempts:   {attempts}")
        Console.WriteLine($"Correct:    {correctAnswers}")
        Console.WriteLine($"Failed:     {failedQuestions}")
        Console.WriteLine($"Start Time: {quizStartTime:yyyy-MM-dd HH:mm:ss}")
        Console.WriteLine($"End Time:   {quizEndTime:yyyy-MM-dd HH:mm:ss}")
        Console.WriteLine()
        Console.WriteLine("Thank you for participating!")
        Console.WriteLine()

        ' Save statistics to file
        SaveStatisticsToFile()

        Console.WriteLine("Press any key to return to main menu...")
        Console.ReadKey()
        Console.WriteLine()
    End Sub

    Private Sub SaveStatisticsToFile()
        Try
            Dim filename As String = $"QuizResults_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            Using writer As New StreamWriter(filename)
                writer.WriteLine("MATHEMATICS QUIZ RESULTS")
                writer.WriteLine("========================")
                writer.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
                writer.WriteLine($"Number of Questions: {totalQuestions}")
                writer.WriteLine()
                writer.WriteLine($"Total Attempts: {attempts}")
                writer.WriteLine($"Correct Answers: {correctAnswers}")
                writer.WriteLine($"Failed Questions: {failedQuestions}")
                writer.WriteLine($"Start Time: {quizStartTime:yyyy-MM-dd HH:mm:ss}")
                writer.WriteLine($"End Time: {quizEndTime:yyyy-MM-dd HH:mm:ss}")
                writer.WriteLine($"Duration: {quizEndTime - quizStartTime}")
                writer.WriteLine()
                writer.WriteLine("Thank you for participating!")
            End Using
            Console.WriteLine($"Statistics saved to {filename}")
        Catch ex As Exception
            Console.WriteLine("Error saving statistics to file: " & ex.Message)
        End Try
    End Sub

    Private Sub ExitApplication()
        Console.WriteLine()
        Console.WriteLine("Thank you for using the Mathematics Quiz Application!")
        Console.WriteLine("Goodbye!")
        Console.WriteLine("Press any key to exit...")
        Console.ReadKey()
    End Sub
End Module