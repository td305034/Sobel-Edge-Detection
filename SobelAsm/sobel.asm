.code
sobelAsm PROC
    ; rcx - ptr (input bitmap)
    ; rdx - resultPtr (output bitmap)
    ; r8 - width 
    ; r9 - height 
    ; stos - stride

    ; push non-volatile registers
    push rbx
    push rbp
    push rsi
    push rdi
    push r12
    push r13
    push r14
    push r15

    mov ebx, [rbp + 48]    
    mov rsi, rbx        ; rbx - stride
    sub rsi, r8         ; rsi - difference between stride and width

    inc rcx
    add rcx, rbx
    inc rdx
    add rdx, rbx

    mov r11, r8    ; r11 - i (column width-2)
    dec r11
    dec r11
    mov r12, r9    ; r12 - j (line height-2)
    dec r12
    dec r12


    cmp r12, 0
    jle ENDLOOP
BEFOREMAINLOOP:
    cmp r11, 8
    jl TAIL
    cmp r11, 0
    jle ENDLOOP

MAINLOOP:
    
    ; reset result registers
    pxor xmm4, xmm4
    pxor xmm9, xmm9

    mov r10, rcx    ; copy of a pointer to current pixel
    sub r10, rbx    ; subtract whole stride

    movq xmm0, QWORD PTR [r10 - 1]          ; load p0
    movq xmm1, QWORD PTR [r10]              ; load p1
    movq xmm2, QWORD PTR [r10 + 1]          ; load p2
    movq xmm3, QWORD PTR [r10 + rbx - 1]    ; load p3
    movq xmm5, QWORD PTR [r10 + rbx + 1]    ; load p5
    movq xmm6, QWORD PTR [r10+2*rbx-1]      ; load p6
    movq xmm7, QWORD PTR [r10+2*rbx]        ; load p7
    movq xmm8, QWORD PTR [r10+2*rbx+1]      ; load p8
    
    ; extend all xmms bytes to words with zeros
    pmovzxbw xmm0, xmm0
    pmovzxbw xmm1, xmm1
    pmovzxbw xmm2, xmm2
    pmovzxbw xmm3, xmm3
    pmovzxbw xmm5, xmm5
    pmovzxbw xmm6, xmm6
    pmovzxbw xmm7, xmm7
    pmovzxbw xmm8, xmm8

    ; apply mask by subtracting and adding pixel values to result register
    psubw xmm4, xmm0
    psubw xmm4, xmm3
    psubw xmm4, xmm3
    psubw xmm4, xmm6
    paddw xmm4, xmm2
    paddw xmm4, xmm5
    paddw xmm4, xmm5
    paddw xmm4, xmm8

    ; apply second mask
    psubw xmm9, xmm6
    psubw xmm9, xmm7
    psubw xmm9, xmm7
    psubw xmm9, xmm8
    paddw xmm9, xmm0
    paddw xmm9, xmm1
    paddw xmm9, xmm1
    paddw xmm9, xmm2
    

    vpabsw xmm4, xmm4       ; module of each word
    vpabsw xmm9, xmm9      
    paddw xmm4, xmm9        ; sum of modules ( |G| = |Gx| + |Gy| )
    packuswb xmm4, xmm4     ; pack usigned words to bytes with saturation
    movq QWORD PTR[rdx], xmm4 ; load result to rdx (8 pixels)
    
    ; increment pointers and iterator
    add rcx, 8
    add rdx, 8
    sub r11, 8
    
    cmp r11, 0
    jle NEXT_ROW
    cmp r11, 8
    jl TAIL
    
    jmp MAINLOOP
    
TAIL:   ; it does exact same thing as main loop, but one by one pixel
    mov rax, 0
    mov r10, rcx
    sub r10, rbx

    mov r15, 0
    mov r14, 0

    mov al, [r10-1]
    sub r15, rax

    mov al, [r10+1]
    add r15, rax

    add r10, rbx
    mov al, [r10+1]
    add r15, rax
    add r15, rax

    mov al, [r10-1]
    sub r15, rax
    sub r15, rax

    add r10, rbx
    mov al, [r10-1]
    sub r15, rax

    mov al, [r10+1]
    add r15, rax

    mov r10, rcx
    sub r10, rbx

    mov al, [r10-1]
    add r14, rax

    mov al, [r10]
    add r14, rax
    add r14, rax

    mov al, [r10+1]
    add r14, rax

    add r10, rbx
    add r10, rbx
    mov al, [r10-1]
    sub r14, rax

    mov al, [r10]
    sub r14, rax
    sub r14, rax

    mov al, [r10+1]
    sub r14, rax

    mov rax, 0
    cmp r15, rax
    jge ABS_GX
    neg r15
ABS_GX:
    mov rax, 0
    cmp r14, rax
    jge ABS_GY
    neg r14
ABS_GY:
    add r15, r14

    mov rax, 255
    cmp r15, rax
    cmovg r15, rax

    mov rax, r15
    mov [rdx], al

    inc rcx
    inc rdx 
    dec r11

    cmp r11, 0
    jle NEXT_ROW
    jmp TAIL

NEXT_ROW:
    dec r12     ; decrement row iterator
    cmp r12, 0
    jle ENDLOOP

    mov r11, r8     ; reset column iterator
    dec r11
    dec r11         ; r11 = width - 2
    add rcx, rsi    ; set pointer to next line, second pixel
    inc rcx
    inc rcx
    add rdx, rsi
    inc rdx
    inc rdx
    
    jmp BEFOREMAINLOOP
    
ENDLOOP:
   
    pop r15
    pop r14
    pop r13
    pop r12
    pop rdi
    pop rsi
    pop rbp
    pop rbx

    ret
sobelAsm ENDP
END