

//?????????????????????????????????????????????????????????????????????????????????
//[header("endings")]
//[serializefield] gameobject endingpanel; // parent ui panel for the ending screen
//[serializefield] textmeshprougui endingtext;
//[serializefield] int maxwronglyadmitted = 3;
//[serializefield] int maxwronglyrejected = 3;

//int wronglyadmittedcount = 0;
//int wronglyrejectedcount = 0;



//bool playerLetIn = (currentOutcome == GuestOutcome.Welcome);

//if (playerLetIn && !guest.shouldAllowIn)
//{
//    wronglyAdmittedCount++;
//}
//else if (!playerLetIn && guest.shouldAllowIn)
//{
//    wronglyRejectedCount++;
//}




//IEnumerator RunGame()
//{
//    wronglyAdmittedCount = 0;
//    wronglyRejectedCount = 0;
//    if (endingPanel != null) endingPanel.SetActive(false);

//    for (int day = 0; day < days.Count; day++)
//    {
//        yield return RunDay(days[day]);
//    }

//    ShowEnding();
//}

//void ShowEnding()
//{
//    endingPanel.SetActive(true);

//    if (wronglyAdmittedCount >= maxWronglyAdmitted && wronglyRejectedCount >= maxWronglyRejected)
//    {
//        endingText.text = "Total Chaos Ending: You let too many threats in AND turned away too many innocent people.";
//    }
//    else if (wronglyAdmittedCount >= maxWronglyAdmitted)
//    {
//        endingText.text = $"Security Breach Ending: You let {wronglyAdmittedCount} dangerous people through.";
//    }
//    else if (wronglyRejectedCount >= maxWronglyRejected)
//    {
//        endingText.text = $"Hanged for Cruelty Ending: You wrongly turned away {wronglyRejectedCount} legitimate guests.";
//    }
//    else
//    {
//        endingText.text = "Good Ending: You survived the shifts and your end is undetermined";
//    }
//}







// Track Mistakes After Each Guest.

//Inside RunGuest(GuestData guest), right after the player finishes their decision
//and you check currentOutcome, compare the player's choice against guest.shouldAllowed:


// Show the Ending After All Guests Are Decided

//Update RunGame() to reset the counters at the start and call ShowEnding() right after the for loop finishes all days.

