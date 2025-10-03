'Andrew Stein
'The purpose of this program is to calculate the gpa of students, students and amount of grades are fluid
'9/26/2022
Option Strict On
Public Class Form1
    Dim intnumberofstudents As Integer
    Dim strnameofstudent() As String = {""}
    'Dim strGradeValuesandNamesoftheStudents(1, 0) As String
    'Dim dblgradevalue() As Double = {}

    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim strgradevalues() As String = {""}
        Dim result As MsgBoxResult = Nothing
        Dim bolloopcondition As Boolean = True
        Dim struserinput As String
        Dim strusername As String = ""
        Dim dblgrossGPAvalue As Double
        Dim dblfinalvalue As Double
        Dim intaccumulater As Integer
        Dim intaccumulaterforloop As Integer

        Try

            Do While bolloopcondition = True

                struserinput = InputBox("Please enter the letter grade you obtained; enter 'done' when you are complete", "What is your GPA?", "ex. A+, A, A-, B+, B, B-")
                struserinput = struserinput.ToUpper
                strusername = txtnameinput.Text
                'insures the user intended to hit cancel
                If struserinput = "" Then
                    result = MsgBox("Did you mean to hit cancel? ", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If

                ElseIf strusername = "" Then
                    MsgBox("Please enter the name of your student")
                    'does the brains of the operation

                ElseIf struserinput = "DONE" Then

                    For intcounter = 1 To intaccumulater
                        intaccumulaterforloop += 1
                        Select Case strgradevalues(intaccumulaterforloop - 1)
                            Case = "A+"
                                dblgrossGPAvalue += 4
                            Case = "A"
                                dblgrossGPAvalue += 4
                            Case = "A-"
                                dblgrossGPAvalue += 3.7
                            Case = "B+"
                                dblgrossGPAvalue += 3.3
                            Case = "B"
                                dblgrossGPAvalue += 3
                            Case = "B-"
                                dblgrossGPAvalue += 2.7
                            Case = "C+"
                                dblgrossGPAvalue += 2.3
                            Case = "C"
                                dblgrossGPAvalue += 2
                            Case = "C-"
                                dblgrossGPAvalue += 1.7
                            Case = "D+"
                                dblgrossGPAvalue += 1.3
                            Case = "D"
                                dblgrossGPAvalue += 1
                            Case = "F"
                                dblgrossGPAvalue += 0
                            Case Else
                                MsgBox("Please enter a valid input")
                                bolloopcondition = False
                        End Select

                    Next

                    If bolloopcondition = True Then
                        dblfinalvalue = dblgrossGPAvalue / intaccumulaterforloop


                        ReDim Preserve strnameofstudent(intnumberofstudents)
                        strnameofstudent(intnumberofstudents) = strusername


                        'ReDim Preserve dblgradevalue(intnumberofstudents)
                        'dblgradevalue(intnumberofstudents) = dblfinalvalue

                        'ReDim Preserve strGradeValuesandNamesoftheStudents(1, intnumberofstudents)
                        'strGradeValuesandNamesoftheStudents(1, intnumberofstudents) = Convert.ToString(dblfinalvalue)
                        'strGradeValuesandNamesoftheStudents(0, intnumberofstudents) = strusername

                        intnumberofstudents += 1
                        'outputs
                        strusername = txtnameinput.Text
                        lstgpaoutput.Items.Add("Your GPA is " & dblfinalvalue & ".")
                        lstnameoutput.Items.Add("Student: " & strusername)
                        bolloopcondition = False

                    Else
                        lstgpaoutput.Items.Add("Numeric Error")
                        lstnameoutput.Items.Add("Numeric Error")

                    End If

                Else
                    'adds the values to the arrays
                    ReDim Preserve strgradevalues(intaccumulater)
                    strgradevalues(intaccumulater) = struserinput

                    intaccumulater += 1
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
            lstgpaoutput.Items.Add("Numeric Error")
            lstnameoutput.Items.Add("Numeric Error")
            bolloopcondition = False

        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
            lstgpaoutput.Items.Add("Overflow Error")
            lstnameoutput.Items.Add("Overflow Error")
            bolloopcondition = False

        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
            lstgpaoutput.Items.Add("Unknown Error")
            lstnameoutput.Items.Add("Unknown Error")
            bolloopcondition = False
        End Try
    End Sub
    Private Sub btnLookup_Click(sender As Object, e As EventArgs) Handles btnLookup.Click
        Dim result As MsgBoxResult = Nothing
        Dim bolloopcondition As Boolean = True
        Dim bolloopvalue As Boolean = True
        Dim struserinput As String = ""
        Dim intmidpoint As Integer
        Dim intupper As Double = strnameofstudent.Length - 1
        Dim intlower As Double = 0
        Try
            Do While bolloopcondition = True

                struserinput = InputBox("Please enter the name you would like to look up", "What is your GPA?", "ex. Andrew, Malachi, John")
                'insures the user intended to hit cancel

                If struserinput = "" Then
                    result = MsgBox("Did you mean to hit cancel? ", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                        bolloopvalue = False
                    End If

                Else
                    bolloopcondition = False

                End If
            Loop

            Array.Sort(strnameofstudent)

            Do While bolloopvalue = True
                If intlower > intupper Then
                    lbloutput.Text = ("Your name of -" & struserinput & "- was not entered. ")
                    bolloopvalue = False

                Else
                    intmidpoint = Convert.ToInt32(intupper + intlower) \ 2

                    If strnameofstudent(intmidpoint) > struserinput Then
                        intupper = intmidpoint - 1

                    ElseIf strnameofstudent(intmidpoint) < struserinput Then
                        intlower = intmidpoint + 1

                    Else
                        lbloutput.Text = ("Your name of -" & strnameofstudent(intmidpoint) & "- was entered. ")
                        bolloopvalue = False
                    End If

                    'If strGradeValuesandNamesoftheStudents(0, intmidpoint) > struserinput Then
                    'intupper = intmidpoint - 1'
                    'ElseIf strGradeValuesandNamesoftheStudents(0, intmidpoint) < struserinput Then
                    'intlower = intmidpoint + 1
                    'Else
                    'lstlookupoutput.Items.Add(strGradeValuesandNamesoftheStudents(0, intmidpoint) & ": " & strGradeValuesandNamesoftheStudents(1, intmidpoint))
                    'bolloopvalue = False
                    'End If
                End If
            Loop

        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
            lstgpaoutput.Items.Add("Numeric Error")
            lstnameoutput.Items.Add("Numeric Error")
            bolloopcondition = False

        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
            lstgpaoutput.Items.Add("Overflow Error")
            lstnameoutput.Items.Add("Overflow Error")
            bolloopcondition = False

        Catch execption As IndexOutOfRangeException
            MsgBox("OutofBounds")
            lstgpaoutput.Items.Add("OutOfBounds Error")
            lstnameoutput.Items.Add("OutOfBounds Error")
            bolloopcondition = False

        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
            lstgpaoutput.Items.Add("Unknown Error")
            lstnameoutput.Items.Add("Unknown Error")
            bolloopcondition = False
        End Try
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtnameinput.Clear()
        lstgpaoutput.Items.Clear()
        lstnameoutput.Items.Clear()
        lbloutput.Text = ""
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
End Class
'input
'
'Andrew
'
'A,A,B,A-
'
'output
'
'Andrew
'
'3.675

'input
'
'John
'
'B,C,A-
'
'output
'
'John
'
'2.9 

'input
'
'Malachi
'
'C+,B,B,A-
'
'output
'
'Malachi
'
'3 

'input: lookup
'
'Andrew
'
'output
'
'He is in there