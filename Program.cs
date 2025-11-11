//*****************************************************************************
//** 474. Ones and Zeroes                                           leetcode **
//*****************************************************************************
//** Zeros and ones in a tangled array,                                      **
//** We seek the most we can fit and stay.                                   **
//** Each string’s a weight in this logic sack,                              **
//** Add with care with no turning back.                                     **
//*****************************************************************************

int findMaxForm(char** strs, int strsSize, int m, int n) {
/*
    int count[50] = {0};
    int coffee = 0;
    for(int i = 0; i < strsSize; i++)
    {
        int hashbrown = 0;
        while(strs[i][hashbrown])
        {
            printf("strs[%d][%d] = %d\n",i,hashbrown,strs[i][hashbrown]);
            count[strs[i][hashbrown]]++;
            hashbrown++;
        }
        printf("count[48] = %d | %d and count[49] = %d | %d\n",count[48],m,count[49],n);
        if((count[48] < m) && (count[49] < n)) 
        {
            coffee++;
            printf("counted\n");
        }
        count[48] = 0;
        count[49] = 0;
    }
    return coffee;
}
*/
    int dp[101][101] = {0}; // dp[i][j] = max subset size with i zeros and j ones
    
    for(int i = 0; i < strsSize; i++)
    {
        int zeros = 0, ones = 0;
        
        // count zeros and ones in current string
        for(int j = 0; strs[i][j]; j++)
        {
            if(strs[i][j] == '0') zeros++;
            else if(strs[i][j] == '1') ones++;
        }

        // process in reverse so each string is only counted once
        for(int z = m; z >= zeros; z--)
        {
            for(int o = n; o >= ones; o--)
            {
                if(dp[z - zeros][o - ones] + 1 > dp[z][o])
                    dp[z][o] = dp[z - zeros][o - ones] + 1;
            }
        }
    }

    return dp[m][n];
}