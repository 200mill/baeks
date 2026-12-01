#include <stdio.h>

long long N[101] = {0, 1, 1, 1, 2, 2, 3, 4, 5, 7, 9};

long long P(int n) {
    if(N[n] == 0) {
        N[n] = P(n-1) + P(n-5);
    }
    return N[n];
}

int main() {
    int t;
    scanf("%d", &t);
    for(int i = 0; i < t; i++) {
        int n;
        scanf("%d", &n);
        printf("%lld\n", P(n));
    }
    return 0;
}