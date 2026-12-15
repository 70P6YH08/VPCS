r = 0.5836
r_pretty = r
print('R0: ' + str(r_pretty))
for i in range(5):
    r_trans = pow(r_pretty,2)
    r__pretty_trans = int(r_trans * 100000000) / 100000000
    print('R' + str(i) + '^2: ' + str(r__pretty_trans))
    
    r_trans_divisible = r__pretty_trans * 100
    r_trans_divider = int(r_trans_divisible)
    if(r_trans_divider != 0):
        r_quotient = r_trans_divisible % r_trans_divider
    else:
        r_quotient = r_trans_divisible
    
    r_pretty = int(r_quotient * 10000) / 10000
    print('R' + str(i+1) + ': ' + str(r_pretty))

print()

r_prev = 0.5836
r_now = 0.2176 
for i in range(6):
    r_next = r_prev * r_now
    r_pretty_next = int(r_next * 100000000) / 100000000
    print('R' + str(i) + 'R' + str(i+1) + '=' + str(r_prev) + '*' + str(r_now) + '=' + str(r_pretty_next))
    
    r_next_divisible = r_pretty_next * 100
    r_next_divider = int(r_next_divisible)
    if(r_trans_divider != 0):
        r_quotient = r_next_divisible % r_next_divider
    else:
        r_quotient = r_next_divisible

    r_prev = r_now
    r_now = int(r_quotient * 10000) / 10000
    print('R' + str(i+2) + ': ' + str(r_now))

print()

g = 927
r = 0.585
for i in range(5):
    y = r * g
    
    r_trans_divisible = y
    r_trans_divider = int(r_trans_divisible)
    if(r_trans_divider != 0):
        r_quotient = r_trans_divisible % r_trans_divider
    else:
        r_quotient = r_trans_divisible
    
    r_next = round(r_quotient * 1000,3) / 1000
    
    print('g' + '*' + 'R' + str(i) + '=' + str(g) + '*' + str(r) + '=' + str(y) + ' ' + 'R' + str(i+1) + '=' + '{g*R' + str(i) + '}=' + str(r_next))
    r = r_next

print()

a = 265
m = 129
x = 122

for i in range(5):
    ax = a * x
    quotient = ax // m
    remains = ax % m
    
    print('a*X' + str(i) + '/m' + '=' + str(a) + '*' + str(x) + '/' + str(m) + '=' + str(quotient) + '*' + str(m) + '+' + str(remains) + ' ' + 'X' + str(i+1) + '=' + str(remains))
    r = round(remains / m, 3)
    x = remains
    print('R' + str(i+1) + '=' + str(remains) + '/' + str(m) + '=' + str(r))

