//*****************************************************************************
//** 1009. Complement of Base 10 Integer                            leetcode **
//*****************************************************************************
//** Binary bits of a number march in orderly place,
//** All the ones turn to zeros as their opposites embrace,
//** Switching every bit reveals the hidden mirrored face,
//** Ending with the complement, its flipped and perfect trace.
//*****************************************************************************

int bitwiseComplement(int n) {
    if(n == 0) return 1;
    int ans = 0;
    int i = 0;
    while (n != 0)
    {
        ans |= (n & 1 ^ 1) << (i++);
        n >>= 1;
    }
    return ans;
}