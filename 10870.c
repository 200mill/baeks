#include <stdio.h>

long long N[21] = {0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89, 144, 233, 377, 610, 987, 1597 };

long long fibo(int n) {
    if(n == 0) return 0;
    if(N[n] == 0) {
        N[n] = fibo(n-1) + fibo(n-2);
    }
    return N[n];
}

int main() {
    int n;
    scanf("%d", &n);
    printf("%lld", fibo(n));
    return 0;
}