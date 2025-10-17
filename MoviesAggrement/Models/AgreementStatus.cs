namespace MoviesAggrement.Models
{

    public enum AgreementStatus
    {
        SetUp = 1,         // Analyst creates the setup
        Review = 2,        // Manager reviews
        SignOff = 3,       // COE signs off
        ReadyToProcess = 4,// Analyst sees ready status
        Revoked = 5        // Agreement revoked
    }
}
