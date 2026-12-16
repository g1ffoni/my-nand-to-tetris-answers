// push constant 17
@17
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 17
@17
D=A
@SP
A=M
M=D
@SP
M=M+1
// eq
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_0.TRUE
D;JEQ
@SP
A=M-1
M=0
@StackTest.CMP_0.END
0;JMP
(StackTest.CMP_0.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_0.END)
// push constant 17
@17
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 16
@16
D=A
@SP
A=M
M=D
@SP
M=M+1
// eq
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_1.TRUE
D;JEQ
@SP
A=M-1
M=0
@StackTest.CMP_1.END
0;JMP
(StackTest.CMP_1.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_1.END)
// push constant 16
@16
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 17
@17
D=A
@SP
A=M
M=D
@SP
M=M+1
// eq
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_2.TRUE
D;JEQ
@SP
A=M-1
M=0
@StackTest.CMP_2.END
0;JMP
(StackTest.CMP_2.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_2.END)
// push constant 892
@892
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 891
@891
D=A
@SP
A=M
M=D
@SP
M=M+1
// lt
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_3.TRUE
D;JLT
@SP
A=M-1
M=0
@StackTest.CMP_3.END
0;JMP
(StackTest.CMP_3.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_3.END)
// push constant 891
@891
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 892
@892
D=A
@SP
A=M
M=D
@SP
M=M+1
// lt
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_4.TRUE
D;JLT
@SP
A=M-1
M=0
@StackTest.CMP_4.END
0;JMP
(StackTest.CMP_4.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_4.END)
// push constant 891
@891
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 891
@891
D=A
@SP
A=M
M=D
@SP
M=M+1
// lt
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_5.TRUE
D;JLT
@SP
A=M-1
M=0
@StackTest.CMP_5.END
0;JMP
(StackTest.CMP_5.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_5.END)
// push constant 32767
@32767
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 32766
@32766
D=A
@SP
A=M
M=D
@SP
M=M+1
// gt
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_6.TRUE
D;JGT
@SP
A=M-1
M=0
@StackTest.CMP_6.END
0;JMP
(StackTest.CMP_6.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_6.END)
// push constant 32766
@32766
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 32767
@32767
D=A
@SP
A=M
M=D
@SP
M=M+1
// gt
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_7.TRUE
D;JGT
@SP
A=M-1
M=0
@StackTest.CMP_7.END
0;JMP
(StackTest.CMP_7.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_7.END)
// push constant 32766
@32766
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 32766
@32766
D=A
@SP
A=M
M=D
@SP
M=M+1
// gt
@SP
AM=M-1
D=M
A=A-1
D=M-D
@StackTest.CMP_8.TRUE
D;JGT
@SP
A=M-1
M=0
@StackTest.CMP_8.END
0;JMP
(StackTest.CMP_8.TRUE)
@SP
A=M-1
M=-1
(StackTest.CMP_8.END)
// push constant 57
@57
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 31
@31
D=A
@SP
A=M
M=D
@SP
M=M+1
// push constant 53
@53
D=A
@SP
A=M
M=D
@SP
M=M+1
// add
@SP
AM=M-1
D=M
A=A-1
M=D+M
// push constant 112
@112
D=A
@SP
A=M
M=D
@SP
M=M+1
// sub
@SP
AM=M-1
D=M
A=A-1
M=M-D
// neg
@SP
A=M-1
M=-M
// and
@SP
AM=M-1
D=M
A=A-1
M=D&M
// push constant 82
@82
D=A
@SP
A=M
M=D
@SP
M=M+1
// or
@SP
AM=M-1
D=M
A=A-1
M=D|M
// not
@SP
A=M-1
M=!M
