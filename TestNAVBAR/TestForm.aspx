<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestForm.aspx.cs" Inherits="TestNAVBAR.TestForm" %>


<!DOCTYPE html>
<html>
<head>
    <script>
function validateForm() {
    var princ = document.forms["myForm"]["principal"].value;
    var interate = document.forms["myForm"]["interestrate"].value;
    var admrate = document.forms["myForm"]["adminrate"].value;
    var period = document.forms["myForm"]["period"].value;
    if (princ == "") {
        alert("Principal is required!!");
        return false;
    }else if  (interate == "") {
        alert("Interest rate is required!!");
        return false;
    } else if (admrate == "") {
        alert("admin rate is required!!");
        return false;
    }
    else if (period == "") {
        alert("Period is required!!");
        return false;
    } else {
        //alert(period);
      //interestamt=interest + adminfee
        var interestamt = (princ * interate) + (princ * admrate);
        var tottal =princ + interestamt;
        document.forms["myForm"][" interestamount"].value = interestamt;
        //document.getElementById("interestamount").value = "My value";
        alert("InterestAmount is "+interestamt +"  TotalAmount:"+tottal);
     
        //document.forms["myForm"][" totalamount"].value = tottal;
        document.getElementById("interestamount").value = "Test";

    }

}
    </script>
</head>
<body>
    <div style="width:100%;margin-left:60px;margin-right:20px;padding-top: 10px;padding-left: 5px;padding-right: 5px;padding-bottom: 10px;border: 1px solid;clear: both;margin: 0 auto;max-width: 1000px;">
        <h4 class="content-wrapper" style="padding-bottom:11px"><u>Loan Modelling</u> </h4><br />
        <form name="myForm" onsubmit="return validateForm()"  >
            <p>   <label><b>Principal:</b></label><input type="text" name="principal" placeholder="e.g 2000"></p><br />
            <p ><br></br> <label><b>Interest Rate:</b></label><input type="text" name="interestrate" placeholder="e.g 0.11"></p>
            <p><br></br><label><b>Admin Rate:</b></label><input type="text" name="adminrate" placeholder="e.g 0.11"></p>
            <p><br></br>   <label><b>Period (Months):</b></label><input type="text" name="period" placeholder="e.g 1"></p>
        <br />
        <p><br /><br /><button id="submit" value="Submit" /><br /></p>
            
            
</form><br />
        <div style="width:100%;margin-left:60px;margin-right:20px;padding-top: 10px;padding-left: 5px;padding-right: 8px;padding-bottom: 10px;border: 1px solid;clear: both;margin: 0 auto;max-width: 1000px;">
            <h4 class="content-wrapper" style="padding-bottom:11px"><u>Results</u> </h4>
            <p><br> <label><b>Total Interest Amount:</b></label><input type="text" name="interestamount" id="interestamount"></p>
            @*<p><br></br><label><b>Admin Amount:</b></label><input type="text" name="adminamount"></p>*@
            <p><br></br>   <label><b>Total Amount:</b></label><input type="text" name="totalamount"></p><br />
            <p><br></br>   <label><b>Payment Date:</b></label><input type="text" name="paydate"></p><br />

        </div>
    </div>
</body>
</html>




