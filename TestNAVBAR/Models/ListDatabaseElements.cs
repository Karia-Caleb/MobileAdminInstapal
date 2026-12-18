using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using TestNAVBAR.Controllers;
using System.Globalization;
using System.Web;
using System.Net.Http;
using System.Configuration;
using System.Data;

namespace TestNAVBAR.Models
{

	  public class ListDatabaseElements
	  {
			BusinessLogic.DataConnections blogic = new BusinessLogic.DataConnections();
			private Utilities.Users ulogic = new Utilities.Users();
			private object myparam;
			string instapal = "";



			public string selectedBankCode
			{
				  get;
				  set;
			}
			public string selectedEmployer
			{
				  get;
				  set;
			}
			public string selectedloancode
			{
				  get;
				  set;
			}
			public string selectedloantype
			{
				  get;
				  set;
			}


			public string selectedReports
			{
				  get;
				  set;
			}
			public string selectedLoanType
			{
				  get;
				  set;
			}
			public string selectedAR
			{
				  get;
				  set;
			}
			public string selectedLoanCodes
			{
				  get;
				  set;
			}
			public string selectedAccountType
			{
				  get;
				  set;
			}
			public string selectedSupermarket
			{
				  get;
				  set;
			}

			public string selectedsupermarketlist2
			{
				  get;
				  set;
			}

			public string LoanUsers360 { get; set; }

			[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
			public DateTime SomeTimeDate { get; set; }

			[Display(Name = "Start date")]
			[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
			[DataType(DataType.Date)]
			public DateTime startdate { get; set; }


			[Display(Name = "End date")]
			[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
			[DataType(DataType.Date)]
			public DateTime enddate { get; set; }






			public string SelectedToAccount
			{
				  get;
				  set;
			}
			public SelectList AccountTypeList
			{
				  get
				  {
						List<object> data = new List<object>();

						data.Add(new { AccountType = "Assets" });
						data.Add(new { AccountType = "Liabilities" });
						data.Add(new { AccountType = "Income" });
						data.Add(new { AccountType = "Expenses" });


						// data.Add("");
						return new SelectList(data, "AccountType", "AccountType", selectedAccountType);

				  }
			}
			public List<Dictionary<string, object>> LoanUser
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "Select a.userid,a.firstname,a.middlename,a.lastname,a.phonenumber,b.loanamount,b.principle,b.rateapplied from LoanUsers a,loanapplications b  where a.phonenumber=b.borrowerphone  ORDER BY userid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["userid"] = rd["userid"];
										  entry["firstname"] = rd["firstname"];
										  entry["middlename"] = rd["middlename"];
										  entry["lastname"] = rd["lastname"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["principle"] = rd["principle"];
										  entry["loanamount"] = rd["loanamount"];
										  entry["rateapplied"] = rd["rateapplied"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
					public List<Dictionary<string, object>> LoanBuyoffs
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "Select a.userid,a.firstname,a.middlename,a.lastname,a.phonenumber,b.loanamount,b.loanid,b.loanbalance,b.principle,b.rateapplied from LoanUsers a,loanapplications b  where a.phonenumber=b.borrowerphone  and b.loanbalance>0 ORDER BY userid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["loanid"] = rd["loanid"];
										  entry["loanbalance"] = rd["loanbalance"];

										  entry["userid"] = rd["userid"];
										  entry["firstname"] = rd["firstname"];
										  entry["middlename"] = rd["middlename"];
										  entry["lastname"] = rd["lastname"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["principle"] = rd["principle"];
										  entry["loanamount"] = rd["loanamount"];
										  entry["rateapplied"] = rd["rateapplied"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public SelectList EmployerList
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select CompanyName +'-'+ CONVERT(varchar(10), ID) companyname from Employers";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { companyname = rd["companyname"], companycode = rd["companyname"] });
									}
							  }
							  return new SelectList(data, "companyname", "companyname", selectedEmployer);
						}
				  }
			}
			public SelectList LoanTypeList
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select loantype +'-'+ CONVERT(varchar(10), loantypeid) loantype from loancodes";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { loantype = rd["loantype"], loancode = rd["loantype"] });
									}
							  }
							  return new SelectList(data, "loantype", "loantype", selectedloancode);
						}
				  }
			}

			public List<Dictionary<string, object>> Audittrail
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select strusername,strusertype,strAction,dtDate,dtTime    from dbo.tbAdminAuditTrail order by auditID desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["strusername"] = rd["strusername"];
										  entry["strusertype"] = rd["strusertype"];
										  entry["strAction"] = rd["strAction"].ToString();
										  entry["dtDate"] = rd["dtDate"];
										  entry["dtTime"] = rd["dtTime"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> AudittrailTime
			{
				  get
				  {
						string sql = "";
						string testss = "";
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						sql = "select strusername,strusertype,strAction,dtDate,dtTime    from dbo.tbAdminAuditTrail " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "order by auditID desc ";//order by dtDate desc
						testss = sql;
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["strusername"] = rd["strusername"];
										  entry["strusertype"] = rd["strusertype"];
										  entry["strAction"] = rd["strAction"].ToString();
										  entry["dtDate"] = rd["dtDate"];
										  entry["dtTime"] = rd["dtTime"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoanSchedule
			{

				  get
				  {
			
						Uri myUri = new Uri(HttpContext.Current.Request.Url.AbsoluteUri);
						string URLs = myUri.AbsolutePath.ToString();
						string[] recordID = URLs.Split('/');
						string IDyetu = recordID[3];
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select a.phone,a.amounttopay,a.dateofpayment, b.loanbalance from loanschedule  a,loanapplications b where a.loanreference=b.loanref and b.loanid='" + IDyetu + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["entryid"] = rd["entryid"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["amounttopay"] = rd["amounttopay"];
										  entry["phone"] = rd["phone"];
										  entry["dateofpayment"] = rd["dateofpayment"].ToString().Replace("12:00:00 AM", "");
										  entry["loanreference"] = rd["loanreference"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> ShoppingDetailsDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select shoppingdate,supermarketname,description,customerphone,shoppingtype FROM ShoppingDetails " + " ORDER BY ID DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["supermarketname"] = rd["supermarketname"];
										  entry["description"] = rd["description"];
										  entry["shoppingdate"] = rd["shoppingdate"].ToString().Replace("12:00:00 AM", "");
										  entry["customerphone"] = rd["customerphone"];
										  entry["shoppingtype"] = rd["shoppingtype"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> ShoppingDetails
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select shoppingdate,supermarketname,description,customerphone,shoppingtype FROM ShoppingDetails " + " ORDER BY ID DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["supermarketname"] = rd["supermarketname"];
										  entry["description"] = rd["description"];
										  entry["shoppingdate"] = rd["shoppingdate"].ToString().Replace("12:00:00 AM", "");
										  entry["customerphone"] = rd["customerphone"];
										  entry["shoppingtype"] = rd["shoppingtype"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> LoanTypesDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanCode,LoanType FROM LoanApplications WHERE loanamount>'0' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loancode"] = rd["loancode"];
										  entry["loantype"] = rd["loantype"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public SelectList supermarketEmployerList
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select supermarketcode  +'||' + supermarketbranch +'|| '+ supermarketname as res from Supermarket";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { companyname = rd["res"], companycode = rd["res"] });
									}
							  }
							  return new SelectList(data, "companyname", "companyname", selectedEmployer);
						}
				  }
			}


			public SelectList newsupermarketlist
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select supermarketcode from Supermarket order by supermarketname";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { companyname = rd["supermarketcode"], companycode = rd["supermarketcode"] });
									}
							  }
							  return new SelectList(data, "supermarketcode", "supermarketcode", selectedEmployer);
						}
				  }
			}
			public SelectList outlets
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select distinct(supermarketname)  as description from supermarket  order by supermarketname ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { description = rd["description"], reportcode = rd["description"] });
									}
							  }
							  return new SelectList(data, "description", "description", selectedEmployer);
						}
				  }
			}


			public SelectList ReportsList
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select CONVERT(varchar(10), id)+'-'+ description description from Reports";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { description = rd["description"], reportcode = rd["description"] });
									}
							  }
							  return new SelectList(data, "description", "description", selectedEmployer);
						}
				  }
			}

			public SelectList paymentmode
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select CONVERT(varchar(10), id)+'-'+ description description from tbPaymentmode";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { description = rd["description"], reportcode = rd["description"] });
									}
							  }
							  return new SelectList(data, "description", "description", selectedEmployer);
						}
				  }
			}


			public SelectList employerslist
			{
				  get
				  {
						List<object> data = new List<object>();
						instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
						string sql = "";

						if (HttpContext.Current.Session["Employerid"].ToString() == "11")
						{
							  sql = "select distinct(companyname)  as company  from employers";
						}
						else
						{
							  sql = "select distinct(companyname)  as company  from employers WHERE  " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString() + "";
						}

						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { company = rd["company"], reportcode = rd["company"] });
									}
							  }
							  return new SelectList(data, "company", "company", selectedEmployer);
						}
				  }
			}
			public SelectList vendor
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select distinct(vendor)  as description from dbo.ShoppingDetails";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { description = rd["description"], reportcode = rd["description"] });
									}
							  }
							  return new SelectList(data, "description", "description", selectedEmployer);
						}
				  }
			}



			public SelectList vendor_stocklist
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select distinct(vendorname)  as description from tb_vendors  order by vendorname ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { description = rd["description"], reportcode = rd["description"] });
									}
							  }
							  return new SelectList(data, "description", "description", selectedEmployer);
						}
				  }
			}


			public SelectList shopping
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select distinct(shoppingtype)  as description from dbo.ShoppingDetails";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { description = rd["description"], reportcode = rd["description"] });
									}
							  }
							  return new SelectList(data, "description", "description", selectedEmployer);
						}
				  }
			}

			public SelectList accountcode
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "Select AccountNo from ChartOfAccounts where selectcode is not NULL";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
					
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { AccountNo = rd["AccountNo"], reportcode = rd["AccountNo"] });
									}
							  }
							  return new SelectList(data, "AccountNo", "AccountNo", selectedEmployer);
						}
				  }
			}

			public SelectList LoansList
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select loanname from LoanTypes";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
					
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { loanname = rd["loanname"], loancode = rd["loanname"] });
									}
							  }
							  return new SelectList(data, "loanname", "loanname", selectedLoanType);
						}
				  }
			}

			public List<Dictionary<string, object>> supermarketlist
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select supermarketcode  +'||' + supermarketbranch +'|| '+ supermarketname as results from Supermarket order by supermarketname";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);

				
						using (rd)
						{
							  if (rd != null && rd.HasRows)

							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										
										  entry["results"] = rd["results"];
										  data.Add(entry);
									}
							  }
							  return data;
						}
				  }
			}

			public List<Dictionary<string, object>> supermarketlist2
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select ID as recordid supermarketcode  +'||' + supermarketbranch +'|| '+ supermarketname as resultsx from Supermarket order by supermarketname";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["recordid"] = rd["recordid"];
										  entry["resultsx"] = rd["resultsx"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public SelectList LoanCodesList
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select loantype from LoanCodes";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
					
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { loantype = rd["loantype"], loancode = rd["loantype"] });
									}
							  }
							  return new SelectList(data, "loantype", "loantype", selectedLoanCodes);
						}
				  }
			}
			public SelectList ARList
			{
				  get
				  {
						List<object> data = new List<object>();

						data.Add(new { acceptrejectflag = "Accept" });
						data.Add(new { acceptrejectflag = "Reject" });
					
						return new SelectList(data, "acceptrejectflag", "acceptrejectflag", selectedAR);

				  }
			}

			public List<Dictionary<string, object>> RegisteredUsers
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = " select * from Users WHERE Approved=0 or Approved is NULL";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["userid"] = rd["userid"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["gender"] = rd["gender"];
										  entry["dateofbirth"] = rd["dateofbirth"];
										  entry["idorpp"] = rd["idorpp"];
										  entry["vrno"] = rd["vrno"];
										  entry["datecreated"] = rd["datecreated"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> RegisteredChurch
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE CustomerGroup='CHURCHES-C00006' and (Approved=0 or Approved is NULL)";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> ApprovedChurch
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE CustomerGroup='CHURCHES-C00006' and Approved=1 and (accountsgenerated is NULL or accountsgenerated=0)";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LinkApprovedChurch
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE CustomerGroup = 'CHURCHES-C00006' and Approved = 1 AND accountsgenerated = 1 AND (allaccountslinked is NULL or allaccountslinked=0)";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> PasswordGenerateList
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE  Approved = 1 AND accountsgenerated = 1 AND (PasswordGenerated is NULL or PasswordGenerated=0) AND (PasswordSend is NULL or PasswordSend=0)";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> PasswordSendList
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE  Approved = 1 AND accountsgenerated = 1 AND PasswordGenerated=1 AND (PasswordSend is NULL or PasswordSend=0)";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}



			public List<Dictionary<string, object>> DeLinkApprovedChurch
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE CustomerGroup = 'CHURCHES-C00006' and Approved = 1 AND accountsgenerated = 1 AND allaccountslinked=1";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> RegisteredChurchAdmins
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2,stationcode,StationBranchCode,BankBranchCode FROM tbUsers WHERE (approved=0 or approved is NULL) AND Section='C' AND Admin='Y'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  entry["stationcode"] = rd["stationcode"];
										  entry["StationBranchCode"] = rd["StationBranchCode"];
										  entry["bankbranchcode"] = rd["BankBranchCode"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LinkCustomerAccounts
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from CustomerAccounts WHERE CustomerNo='" + System.Web.HttpContext.Current.Session["CustomerID"].ToString() + "' AND (Linked is NULL or Linked=0) ORDER BY accountid ASC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["accountid"] = rd["accountid"];
										  entry["accountno"] = rd["accountno"];
										  entry["customerno"] = rd["customerno"];
										  entry["product"] = rd["product"];
										  entry["currency"] = rd["currency"];
										  entry["category"] = rd["category"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> DeLinkCustomerAccounts
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from CustomerAccounts WHERE CustomerNo='" + System.Web.HttpContext.Current.Session["CustomerID"].ToString() + "' AND Linked=1 ORDER BY accountid ASC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["accountid"] = rd["accountid"];
										  entry["accountno"] = rd["accountno"];
										  entry["customerno"] = rd["customerno"];
										  entry["product"] = rd["product"];
										  entry["currency"] = rd["currency"];
										  entry["category"] = rd["category"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> RegisteredVendorAdmins
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2,stationcode,StationBranchCode,BankBranchCode FROM tbUsers WHERE (approved=0 or approved is NULL) AND Section='V' AND Admin='Y'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  entry["stationcode"] = rd["stationcode"];
										  entry["StationBranchCode"] = rd["StationBranchCode"];
										  entry["bankbranchcode"] = rd["BankBranchCode"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> RegisteredChurchUsers
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy, createDate,Email1,Email2,Mobile1,approved,Mobile2 FROM tbUsers";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  if (rd["approved"].ToString() == "True") { entry["approved"] = "True"; } else { entry["approved"] = "False"; }


										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> employers
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT * from Employers";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["companyname"] = rd["companyname"];
										  entry["ID"] = rd["ID"];

										  entry["website"] = rd["website"];
										  entry["HRcontact"] = rd["HRcontact"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["Collectionfee"] = rd["Collectionfee"];
										  entry["CollectionAccount"] = rd["CollectionAccount"];
										  entry["companyAccount"] = rd["companyAccount"];
										  entry["ExpectedSalaryDate"] = rd["ExpectedSalaryDate"];
										  entry["phoneno"] = rd["phoneno"];
										  if (rd["CanprocessSalary"].ToString() == "True") { entry["CanprocessSalary"] = "True"; } else { entry["CanprocessSalary"] = "False"; }
										  if (rd["isApproved"].ToString() == "True") { entry["isApproved"] = "True"; } else { entry["isApproved"] = "False"; }
										  if (rd["active"].ToString() == "True") { entry["active"] = "True"; } else { entry["active"] = "False"; }
										  if (rd["CanprocessSalary"].ToString() == "CanprocessSalary") { entry["active"] = "True"; } else { entry["CanprocessSalary"] = "False"; }


										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> RegisteredChurchUsersdates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy, createDate,Email1,Email2,Mobile1,Mobile2 ,approved FROM tbUsers " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  if (rd["approved"].ToString() == "True") { entry["approved"] = "True"; } else { entry["approved"] = "False"; }
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> PayChannelsList
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from dbo.tbPayChannels WHERE Active=0";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["channelname"] = rd["channelname"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> RegisteredUsersApproved
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2  FROM tbUsers WHERE approved=1";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> CallLogs
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "";
						sql = "select top 20 calllogid,phonenumber,callDate,Duration,CallType,CustomerPhone,DateLogged from CallLogs Order By calllogid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["calllogid"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["calldate"] = rd["calldate"];
										  entry["duration"] = rd["duration"];
										  entry["calltype"] = rd["calltype"];
										  entry["customerphone"] = rd["customerphone"];
										  entry["datelogged"] = rd["datelogged"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> CallLogDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select calllogid,phonenumber,callDate,Duration,CallType,CustomerPhone,DateLogged from CallLogs " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["calllogid"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["calldate"] = rd["calldate"];
										  entry["duration"] = rd["duration"];
										  entry["calltype"] = rd["calltype"];
										  entry["customerphone"] = rd["customerphone"];
										  entry["datelogged"] = rd["datelogged"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> SMSLogs
			{
				  get
				  {


						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  SMSLogId,PhoneNumber Recipient,Sender,Message from SMSLogs where DATEDIFF(day,transdate,getdate()) between 0 and 30  ORDER BY smslogid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["smslogid"];
										  entry["recipient"] = rd["recipient"];
										  entry["sender"] = rd["sender"];
										  entry["message"] = rd["message"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> SMSLogsportal
			{
				  get
				  {


						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  message,senttime,sender,customerphone from customerenquiries_ALL order by messageid desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["message"] = rd["message"];
										  entry["senttime"] = rd["senttime"];
										  entry["sender"] = rd["sender"];
										  entry["customerphone"] = rd["customerphone"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> SMSLogsDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select SMSLogId,PhoneNumber Recipient,Sender,Message from SMSLogs  " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["smslogid"];
										  entry["recipient"] = rd["recipient"];
										  entry["sender"] = rd["sender"];
										  entry["message"] = rd["message"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoanUsers
			{
				  get
				  {
						instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
						string sql = "";
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						if (HttpContext.Current.Session["Employerid"].ToString() == "11")
						{
							  sql = "Select  a.iprscheckdescription,a.UserId,a.FirstName,a.LastName,a.EmailAddress,a.PhoneNumber,a.DateOfBirth,a.Gender,a.FacebookLink,a.googleLink,a.idno,a.datecreated,b.companyname from LoanUsers a,employers b where a.employerid=b.ID ORDER BY userid DESC";
						}
						else
						{
							  sql = "Select  a.iprscheckdescription,a.UserId,a.FirstName,a.LastName,a.EmailAddress,a.PhoneNumber,a.DateOfBirth,a.Gender,a.FacebookLink,a.googleLink,a.idno,a.datecreated,b.companyname from LoanUsers a,employers b where a.employerid=b.ID  AND  " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString() + " ORDER BY userid DESC";
						}
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["userid"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["companyname"] = rd["companyname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["dateofbirth"] = rd["dateofbirth"];
										  entry["gender"] = rd["gender"];
										  entry["idno"] = rd["idno"];
										  entry["datecreated"] = rd["datecreated"];
										  entry["iprscheckdescription"] = rd["iprscheckdescription"];




										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> LoanUsersDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql =" select a.iprscheckdescription, a.UserId,a.FirstName,a.LastName,a.EmailAddress,a.PhoneNumber,a.DateOfBirth,a.Gender,a.FacebookLink,a.googleLink,a.idno,a.datecreated,b.companyname from LoanUsers a, employers b   " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " and  a.employerid = b.ID ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["userid"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["companyname"] = rd["companyname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["dateofbirth"] = rd["dateofbirth"];
										  entry["gender"] = rd["gender"];
										  entry["idno"] = rd["idno"];
										  entry["datecreated"] = rd["datecreated"];
										  entry["iprscheckdescription"] = rd["iprscheckdescription"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoanUsers360x(string phone)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "Select UserId,FirstName,MiddleName,LastName,EmailAddress,PhoneNumber,DateOfBirth,Gender,FacebookLink,googleLink from LoanUSers where PhoneNumber = '" + phone.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{

										  entry["id"] = rd["userid"].ToString();
										  entry["firstname"] = rd["firstname"].ToString();
										  entry["middlename"] = rd["middlename"].ToString();
										  entry["lastname"] = rd["lastname"].ToString();
										  entry["emailaddress"] = rd["emailaddress"].ToString();
										  entry["phonenumber"] = rd["phonenumber"].ToString();
										  entry["dateofbirth"] = rd["dateofbirth"].ToString();
										  entry["gender"] = rd["gender"].ToString();
										  data.Add(entry);
									}
							  }
							  return data;
						}
				  }
			}

			public List<Dictionary<string, object>> LoanUsers360xshopping(string phone)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "Select UserId,FirstName,MiddleName,LastName,EmailAddress,PhoneNumber,DateOfBirth,Gender,FacebookLink,googleLink from LoanUSers where PhoneNumber = '" + phone.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);



						sql = "select  count(borrowerphone) as results from dbo.loanapplications where loancode='L0003' and borrowerphone = " + phone.ToString() + "";
						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{

										  entry["shoppingloan"] = rd["results"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoanUserscredit(string phone)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "EXEC creditScore '" + phone.ToString() + "'";
						blogic.RunNonQuery(sql);

						System.Threading.Thread.Sleep(500);


						sql = "select  * from dbo.loanapplications where  borrowerphone = '" + phone.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);



						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  entry["paymentscore"] = rd["paymentscore"];
										  entry["mpesascore"] = rd["mpesascore"];
										  entry["Avaragescore"] = 0;
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["crbcreditscore"] = rd["crbcreditscore"];
										  entry["iprscheckdescription"] = rd["iprscheckdescription"];

										  data.Add(entry);




									}
							  }
						}
						return data;
				  }
			}



			public List<Dictionary<string, object>> customeridno(string phone)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "";


						sql = "select  idno from dbo.loanusers where phonenumber= '" + phone.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);



						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  entry["id"] = rd["idno"];

										  data.Add(entry);




									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> smscount(string phone)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select count(*) total,sum(case when sender = 'KCB' then 1 else 0 end) KCB,sum(case when sender = 'EQUITY' then 1 else 0 end) EQUITY from smslogs where phonenumber= '" + phone.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);




						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  entry["KCB"] = rd["KCB"];
										  entry["EQUITY"] = rd["EQUITY"];


									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> LoanUsers360xsummary(string phone)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "Select UserId,FirstName,MiddleName,LastName,EmailAddress,PhoneNumber,DateOfBirth,Gender,FacebookLink,googleLink from LoanUSers where PhoneNumber = '" + phone.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);



						sql = "select  count(borrowerphone) as results from dbo.loanapplications where   LoanApproved='0' and LoanDisbursed='0' and Vetted='NO' and VettingStatus='PENDINGREVIEW' and borrowerphone = '" + phone.ToString() + "'";
						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{

										  entry["shoppingloan"] = rd["results"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}



			public List<Dictionary<string, object>> LoansDisbursed
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select a.actionedby,a. LoanId,a.BorrowerPhone Phone,(select firstname+' '+lastname from LoanUsers where phonenumber=Borrowerphone)as name,a.BorrowDate,a.LoanAmount,a.LoanBalance,a.LoanDisbursedate,a.ApproverName,b.companyname FROM LoanApplications a,employers b WHERE a.employerid=b.ID AND LoanDisbursed='1' and loanapproved='1' and loancode NOT LIKE 'L003' ORDER BY LoanDisbursedate DESC ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["name"] = rd["name"];
										  entry["companyname"] = rd["companyname"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  entry["actionedby"] = rd["actionedby"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> LoansDisbursedDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select a.actionedby,a. LoanId,a.BorrowerPhone Phone,(select firstname+' '+lastname from LoanUsers where phonenumber=Borrowerphone)as name,a.BorrowDate,a.LoanAmount,a.LoanBalance,a.LoanDisbursedate,a.ApproverName,b.companyname FROM LoanApplications a,employers b  " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " and LoanDisbursed='1'  AND a.employerid=b.ID ORDER BY LoanDisbursedate DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["name"] = rd["name"];
										  entry["phonenumber"] = rd["phone"];
										  entry["companyname"] = rd["companyname"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  entry["actionedby"] = rd["actionedby"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoansForReview
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanApproved='0' and LoanDisbursed='0' and Vetted='NO' and VettingStatus='PENDINGREVIEW'  " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  entry["approvername"] = rd["approvername"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> LoansForReview360(string phoneno)
			{

				  {
						string sqls = "Exec creditScore'" + phoneno + "'";
						blogic.RunNonQuery(sqls);

						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select firstname+ ' ' +middlename  as names,LoanId,BorrowerPhone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName,paymentscore FROM         dbo.LoanUsers INNER JOIN dbo.loanapplications ON dbo.LoanUsers.phonenumber = dbo.loanapplications.borrowerphone WHERE LoanApproved = '0' and LoanDisbursed = '0' and Vetted = 'NO' and VettingStatus = 'PENDINGREVIEW' or VettingStatus = 'RECEIVED AWAITING HR' and BorrowerPhone=" + phoneno + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["names"] = rd["names"];
										  entry["phonenumber"] = rd["BorrowerPhone"];
										  entry["borrowdate"] = rd["borrowdate"];
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"];
										  entry["approvername"] = rd["approvername"];

										  if (rd["paymentscore"].ToString() == "")
										  {
												entry["paymentscore"] = "0";
										  }

										  else

										  {
												entry["paymentscore"] = rd["paymentscore"];
										  }

										  data.Add(entry);


									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoansForReviewDashboard()
			{


				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "exec dashboardsummary";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  string res = rd["results"].ToString();
										  res.Split('|');

										  entry["appliedloans"] = rd["results"];
										  //entry["loanspendingreview"] = res[1];
										  //entry["loansdisuburesd"] = res[2];
										  //entry["loansrejected"] = res[3];
										  //entry["shoppingsummary"] = res[4];
										  //entry["salaryadvancesummary"] = res[5]; 

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public string LoansForReview360xdashboard()
			{

				  {
						string results = "";
						string sql = "exec dashboardsummary";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  results = rd["results"].ToString();

									}
							  }
						}
						return results;
				  }
			}

			public string Loanscreditscore(string phonenumber)
			{

				  {
						string results = "";
						string sql = "exec creditScore'" + phonenumber + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  results = rd["results"].ToString();

									}
							  }
						}
						return results;
				  }
			}



			public List<Dictionary<string, object>> LoansForReview360x(string phoneno)
			{

				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select count(borrowerphone) as results from loanapplications WHERE LoanApproved = '0' and LoanDisbursed = '0' and Vetted = 'NO' and VettingStatus = 'PENDINGREVIEW' or VettingStatus = 'RECEIVED AWAITING HR' and BorrowerPhone='" + phoneno + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["results"] = rd["results"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> clearedloans(string phoneno)
			{

				  {
						Dictionary<string, object> entry = new Dictionary<string, object>();
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select count(borrowerphone) as results from loanapplications where loancleared='1' and loandisbursed='1' and  loancode='L0002' and borrowerphone='" + phoneno + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  entry["shopping"] = rd["results"];
										  //data.Add(entry);
									}
							  }
						}
						sql = "select count(borrowerphone) as results from loanapplications where loancleared='1' and loandisbursed='1' and  loancode='L0001' and borrowerphone='" + phoneno + "'";
						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  entry["cash"] = rd["results"];
										  //data.Add(entry);
									}
							  }
						}


						if (entry.Count > 0)
						{
							  data.Add(entry);
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> Loanstatements(string loanid)
			{

				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from paymenthistory  where loanref='" + loanid + "' order by paymentid ASC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["paymentdate"] = rd["paymentdate"];
										  entry["transactioncode"] = rd["loanref"];
										  entry["transamount"] = rd["transamount"];
										  entry["balance"] = rd["balance"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public string SMS360x(string phoneno)
			{

				  {
						string res = "";
						string sql = "exec smssummary '" + phoneno + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{


										  res = rd["results"].ToString();

									}
							  }
						}
						return res;
				  }
			}

			//SELECT sum(amounttransacted)/COUNT(*)/datediff(day, dateadd(month, -1, GETDATE()),GETDATE()) from smslogs where phonenumber='254720207273' and  sender='MPESA' and transdate > DATEADD(month, -1, GETDATE())
						public string getrights()

			{

				  string strUsername = "";
				  MyGlobalVariables.username = strUsername;

				  Boolean status = ulogic.SessionRights(strUsername, ref MyGlobalVariables.userrights);

				  MyGlobalVariables.userrightsx = MyGlobalVariables.userrights;

				  MyGlobalVariables.username = System.Web.HttpContext.Current.Session["fullnames"].ToString();

				  return "";
			}

			public string mpesascore(string phoneno)
			{

				  {
						string res = "";
						string sql = "select (sum(amounttransacted) /30) as results from SMSlogs WHERE phonenumber='" + phoneno + "' and sender='MPESA' AND DATEDIFF(day,transdate,Getdate())<=30";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{


										  res = rd["results"].ToString();

									}
							  }
						}
						return res;
				  }
			}



			public string myphoto(string phoneno)
			{

				  {
						byte pass = 0;
						string strData = "";
						string sql = "select customerphoto from loanusers where phonenumber='" + phoneno + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{

										  byte[] byteData = (byte[])rd[0];
										  strData = System.Text.Encoding.UTF8.GetString(byteData);



									}
							  }
						}

						return strData;
				  }
			}

			public string getloanexcessamt(string phoneno)
			{

				  {
						string res = "";
						string sql = "select sum(excessamount) as results from dbo.tboverpaidloans where phonenumber='" + phoneno + "' and ispaidback=0";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{


										  res = rd["results"].ToString();

									}
							  }
						}

						if (res == "") { res = "0"; }

						return res;

				  }
			}
			public string getid(string phoneno)
			{

				  {
						string res = "";
						string sql = "select  idno from dbo.loanusers where phonenumber='" + phoneno.ToString() + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);



						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  res = rd["idno"].ToString();

									}
							  }
						}
						return res;
				  }
			}


			public string inquiries()
			{

				  {
						string res = "";
						string sql = "SELECT count(messageid) as cnt from customerenquiries where responded='0'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);



						rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									if (rd.Read())
									{


										  res = rd["cnt"].ToString();

									}
							  }
						}
						return res;
				  }
			}


			public string getpaymentscore(string phoneno)
			{

				  {
						string res = "";
						string sql = "select paymentscore  from loanapplications  where borrowerphone ='" + phoneno + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{


										  res = rd["paymentscore"].ToString();

									}
							  }
						}
						return res;
				  }
			}


			public string datascrub(string phoneno)
			{

				  {
						string res = "";
						string sql = "select paymentscore  from loanapplications  where borrowerphone ='" + phoneno + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{


										  res = rd["paymentscore"].ToString();

									}
							  }
						}
						return res;
				  }
			}


			public string getuserights(string username)
			{

				  {
						string res = "";
						string sql = " select userlevel + '|' + CONVERT(varchar(10), clientregister)  + '|'+ CONVERT(varchar(10), parameters)  + '|'+ CONVERT(varchar(10), usermanagement)+ '|'+ CONVERT(varchar(10), salaryadvance)   as results from tbUsers where ID='" + username + "'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{


										  res = rd["results"].ToString();

									}
							  }
						}
						return res;
				  }
			}



			public string getsupermarketcode()
			{

				  {
						string SCODE = "";
						Random generator = new Random();
						SCODE = generator.Next(0, 1000000).ToString("D6");
						return "S" + SCODE;
				  }
			}
			public List<Dictionary<string, object>> ReviewedLoans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						// string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanApproved='0' and LoanDisbursed='0' and Vetted='YES' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						string sql = "select a.actionedby , a.LoanId,a.BorrowerPhone Phone,a.mpesascore as mpesaavg,b.FirstName,b.lastname,b.idno,a.BorrowDate,b.deliquencystatusdescription,b.deliquencystatuscode,a.paymentscore,a.principle,a.LoanType FROM LoanApplications a, LoanUsers b WHERE a.LoanApproved='1' and a.LoanDisbursed='1' and a.Vetted='YES' and a.borroweruniqueid = b.uniqueid and a.loancode NOT LIKE 'L08' ORDER BY loanid DESC";

						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"]; 
										  entry["idno"] = rd["idno"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["mpesaavg"] = rd["mpesaavg"];
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["paymentscore"] = rd["paymentscore"];
										  entry["principle"] = rd["principle"];
										  entry["loantype"] = rd["loantype"];
										  entry["actionedby"] = rd["actionedby"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> ReviewedLoansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						// string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanApproved='0' and LoanDisbursed='0' and Vetted='YES' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria";
						string sql = "select a.actionedby , a.LoanId,a.BorrowerPhone Phone,a.mpesascore as mpesaavg,b.FirstName,a.BorrowDate,b.deliquencystatusdescription,b.deliquencystatuscode,a.paymentscore,a.principle,a.LoanType FROM LoanApplications a, LoanUsers b WHERE a.LoanApproved='1' and a.LoanDisbursed='1' and a.Vetted='YES' and a.borroweruniqueid = b.uniqueid and a.loancode NOT LIKE 'L08' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " ORDER BY loanid DESC";

						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["firstname"] = rd["firstname"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["mpesaavg"] = rd["mpesaavg"];
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["paymentscore"] = rd["paymentscore"];
										  entry["principle"] = rd["principle"];
										  entry["loantype"] = rd["loantype"];
										  entry["actionedby"] = rd["actionedby"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> Reports
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * FROM Reports ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["description"] = rd["description"];
										  entry["reportpath"] = rd["reportpath"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
		
			public List<Dictionary<string, object>> PendingReviewLoans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "";
						string hapaa = "";
					
						sql = "select  a.loancode,a.LoanId,a.applicationdate,a.loanref,a.BorrowerPhone Phone, a.mpesascore mpesaavg,b.FirstName,a.BorrowDate,b.deliquencystatusdescription,b.deliquencystatuscode,a.paymentscore,a.principle,a.interestamount,a.loanamount,a.rateapplied,a.repayperiod,a.adminfee,a.LoanType FROM LoanApplications a, LoanUsers b WHERE a.Loandisbursed = '0'and loanapproved='0' and vetted='NO' and a.borroweruniqueid = b.uniqueid and a.loancode NOT LIKE 'L08' ORDER BY loanid DESC";
						hapaa = sql;
						
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["loancode"] = rd["loancode"];
										  entry["loanref"] = rd["loanref"];
										  entry["phonenumber"] = rd["phone"];
										  entry["firstname"] = rd["firstname"];
										  entry["borrowdate"] = rd["applicationdate"].ToString().Replace("12:00:00 AM", "");
										  entry["mpesaavg"] = rd["mpesaavg"];
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["paymentscore"] = rd["paymentscore"];
										  entry["principle"] = rd["principle"];
										  entry["interestamount"] = rd["interestamount"];
										  entry["loanamount"] = rd["loanamount"];
										  entry["rateapplied"] = rd["rateapplied"];
										  entry["repayperiod"] = rd["repayperiod"];
										  entry["adminfee"] = rd["adminfee"];
										  entry["loantype"] = rd["loantype"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}



			public List<Dictionary<string, object>> overpaidloans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();

						
						string sql = "select  phonenumber,loanref,excessamount,paymentdate,loanamount,LoanType,dateloancleared,firstname + ' ' + lastname as names from vw_overpaid";

						
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["loanref"] = rd["loanref"];
										  entry["excessamount"] = rd["excessamount"];
										  entry["paymentdate"] = rd["paymentdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["LoanType"] = rd["LoanType"];
										  entry["names"] = rd["names"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> AppliedLoans
			{
				  get
				  {
						instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
						string sql = "";
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						if (HttpContext.Current.Session["Employerid"].ToString() == "11")
						{
					/* sql = "select  loanref,LoanId,BorrowerPhone Phone,BorrowDate,applicationdate,LoanAmount,LoanType, LoanCode FROM LoanApplications  WHERE LoanAmount>'0' and loanapproved=0 and loandisbursed not in ('1','2')and loancode NOT LIKE 'L08'  ORDER BY loanid DESC";
       */
					sql = "select* from loanapplications";

					// i am getting all the applied loans without fil


                }
						else
						{

							 /* sql = "select  loanref,LoanId,BorrowerPhone Phone,BorrowDate,applicationdate,LoanAmount,LoanType, LoanCode FROM LoanApplications  WHERE LoanAmount>'0' and loanapproved=0 and loandisbursed not in ('1','2')and loancode NOT LIKE 'L08' and employerid='" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";
            */         sql = "select* from loanapplications where employerid='" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";

                }


						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["borrowerphone"] = rd["borrowerphone"];


										  entry["borrowdate"] = rd["applicationdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["loanref"] = rd["loanref"];


										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}





			public List<Dictionary<string, object>> redeemdiscount
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select customerphone,  sum(ROUND(CAST(DiscountPrice AS decimal(18,2)), 2)) as discount from ShoppingDetails   where (discountredeemed=0 or discountredeemed is null)  group by customerphone";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["phonenumber"] = rd["customerphone"];


										  entry["totals"] = rd["discount"].ToString();

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> redeemdiscountdates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select customerphone,  sum(ROUND(CAST(DiscountPrice AS decimal(18,2)), 2)) as discount from ShoppingDetails  where  " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "  and (discountredeemed=0 or discountredeemed is null)   group by customerphone";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["phonenumber"] = rd["customerphone"];


										  entry["totals"] = rd["discount"].ToString();

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> AppliedLoans_index
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select Top 20 LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanType, LoanCode FROM LoanApplications  WHERE LoanAmount>'0' and loancode NOT LIKE 'L08' ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> capturedattendants
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select Top 20 selectedemployer,tillnumber,supermarketattendant,attendantphone,CreateBy,CreateDate FROM SupermarketAttendant order by id DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["selectedemployer"] = rd["selectedemployer"];
										  entry["tillnumber"] = rd["tillnumber"];
										  entry["supermarketattendant"] = rd["supermarketattendant"];
										  entry["attendantphone"] = rd["attendantphone"];


										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> AppliedLoansstatementsDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  loanref,LoanId,BorrowerPhone Phone,BorrowDate,applicationdate,LoanAmount,LoanType, LoanCode FROM LoanApplications  WHERE LoanAmount>='0' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " and loandisbursed ='1' and loancode NOT LIKE 'L08' ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["loanref"] = rd["loanref"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> AppliedLoansstatements
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  loanref,LoanId,BorrowerPhone Phone,BorrowDate,applicationdate,LoanAmount,LoanType, LoanCode FROM LoanApplications  WHERE LoanAmount>='0'  and loandisbursed ='1' and loancode NOT LIKE 'L08' ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["loanref"] = rd["loanref"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> AppliedLoansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select loanref,LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanType, LoanCode FROM LoanApplications WHERE LoanAmount>'0' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["loanref"] = rd["loanref"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> Rejectedloans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						// string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanApproved='0' and LoanDisbursed='0' and Vetted='YES' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						string sql = "select  a.actionedby, a.LoanId,a.BorrowerPhone Phone, a.mpesascore as mpesaavg,b.FirstName,b.lastname,a.BorrowDate,b.deliquencystatusdescription,b.deliquencystatuscode,a.paymentscore,a.principle,a.LoanType FROM LoanApplications a, LoanUsers b WHERE a.LoanApproved='0' and a.LoanDisbursed='2' and a.borroweruniqueid = b.uniqueid and a.loancode NOT LIKE 'L08' ORDER BY loanid DESC";

						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["mpesaavg"] = rd["mpesaavg"];
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["paymentscore"] = rd["paymentscore"];
										  entry["principle"] = rd["principle"];
										  entry["loantype"] = rd["loantype"];
										  entry["actionedby"] = rd["actionedby"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> RejectedloansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						// string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanApproved='0' and LoanDisbursed='0' and Vetted='YES' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						string sql = "select  a.actionedby, a.LoanId,a.BorrowerPhone Phone, a.mpesascore as mpesaavg,b.FirstName,a.BorrowDate,b.deliquencystatusdescription,b.deliquencystatuscode,a.paymentscore,a.principle,a.LoanType FROM LoanApplications a, LoanUsers b WHERE a.LoanApproved='0' and a.LoanDisbursed='0' and a.Vetted='YES' and a.borroweruniqueid = b.uniqueid and a.loancode NOT LIKE 'L08' ORDER BY loanid DESC " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";

						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["firstname"] = rd["firstname"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["mpesaavg"] = rd["mpesaavg"];
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["paymentscore"] = rd["paymentscore"];
										  entry["principle"] = rd["principle"];
										  entry["loantype"] = rd["loantype"];
										  entry["actionedby"] = rd["actionedby"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Rejectedloanslist
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						// string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanApproved='0' and LoanDisbursed='0' and Vetted='YES' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						string sql = "select  a.LoanId,a.BorrowerPhone Phone, (select(sum(amounttransacted)) / COUNT(*) as TranAmount from smslogs where phonenumber = a.borrowerphone)as mpesaavg,b.FirstName,a.BorrowDate,b.deliquencystatusdescription,b.deliquencystatuscode,a.paymentscore,a.principle,a.LoanType FROM LoanApplications a, LoanUsers b WHERE a.LoanApproved='0' and a.LoanDisbursed='0' and a.Vetted='YES' and a.borroweruniqueid = b.uniqueid and a.loancode NOT LIKE 'L08' ORDER BY loanid DESC";

						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["firstname"] = rd["firstname"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["mpesaavg"] = rd["mpesaavg"];
										  entry["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  entry["deliquencystatuscode"] = rd["deliquencystatuscode"];
										  entry["paymentscore"] = rd["paymentscore"];
										  entry["principle"] = rd["principle"];
										  entry["loantype"] = rd["loantype"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoanTypes
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select top 20 a.firstname,a.lastname,b.LoanId,b.BorrowerPhone Phone,b.BorrowDate,b.LoanAmount,b.LoanBalance,b.LoanCode,b.LoanType FROM LoanApplications b,loanusers a where b.employerid=a.employerid  ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loancode"] = rd["loancode"];
										  entry["loantype"] = rd["loantype"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


        public List<Dictionary<string, object>> AppliedAdvances
        {
            get
            {
                instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
                string sql = "";
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
                if (HttpContext.Current.Session["Employerid"].ToString() == "11")
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone, b.CompanyName employername,a.BorrowDate,a.LoanAmount,a.employername FROM LoanApplications a,Employers b WHERE  a.LoanApproved='0' and a.LoanDisbursed='0' and a.acceptrejectflag='0' and a.loancode='L0003' and a.sentforreview='0' and a.employerID=b.ID";
                }
                else
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone, b.CompanyName employername,a.BorrowDate,a.LoanAmount FROM LoanApplications a,Employers b WHERE a.LoanApproved='0' and a.LoanDisbursed='0' and a.acceptrejectflag='0' and a.loancode='L0003' and a.sentforreview='0' AND a.employerid=b.ID and a.employerid  ='" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";
                }
                SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            Dictionary<string, object> entry = new Dictionary<string, object>();
                            entry["id"] = rd["loanid"];
                            entry["phonenumber"] = rd["phone"];
                            entry["employername"] = rd["employername"];
                            entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
                            entry["loanamount"] = rd["loanamount"];
                            data.Add(entry);
                        }
                    }
                }
                return data;
            }
        }
        public string getemployer
			{
				  get
				  {
						instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
						string employers = "";
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						if (HttpContext.Current.Session["Employerid"].ToString() == "11")
						{
							   employers = blogic.RunStringReturnStringValue("select ID from [dbo].[Employers]  ");
						}
						else
						{
							   employers = blogic.RunStringReturnStringValue("select ID from [dbo].[Employers]   AND  " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString() + "");
						}
							

						return employers;
				  }
			}

			//  public string getemployer
			//  {
			//      get
			//      {
			//instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
			//string sql = "";
			//List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
			//if (HttpContext.Current.Session["ID"].ToString() == "11") 
			//{
			//	  sql = "select compayname from [dbo].[Employers] ";
			//}
			//else
			//{
			//	  sql = "select compayname from [dbo].[Employers]    where  " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString()+"";
			//}

			//return selectedEmployer;
			//      }
			//  }
			public List<Dictionary<string, object>> LoansPendingReview
			{
				  get
				  {
						instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
						string sql = "";
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						if (HttpContext.Current.Session["Employerid"].ToString() == "11")
						{
							  sql = "select a.LoanId,a.BorrowerPhone Phone,b.CompanyName employername,a.BorrowDate,a.LoanAmount,a.employername FROM LoanApplications a,Employers b WHERE  a.employername=b.CompanyName and a.loanapproved='0' and a.loandisbursed='0' and a.vetted='YES' and a.sentforreview='1'";
						}

						else
						{
							  sql = "select a.LoanId,a.BorrowerPhone Phone,b.CompanyName employername,a.BorrowDate,a.LoanAmount FROM LoanApplications a,Employers b WHERE a.loanapproved='0' and a.loandisbursed='0' and a.vetted='YES' and a.sentforreview='1' and a.Employerid=b.id AND  " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString() + "";
						}

						//string sql = "select a.LoanId,a.BorrowerPhone Phone,b.CompanyName employername,a.BorrowDate,a.LoanAmount FROM LoanApplications a,Employers b WHERE a.loanapproved=0 and a.loandisbursed=0 and a.vetted='YES' and a.sentforreview=1 and a.Employerid=b.id";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  //u had gven it an alias by the name Phone so it returns the column name as phone instead of borrowerphone.try again
										  entry["borrowerphone"] = rd["phone"];
										  entry["employername"] = rd["employername"];
										  entry["borrowdate"] = rd["borrowdate"];
										  entry["loanamount"] = rd["loanamount"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}



        public List<Dictionary<string, object>> AcceptedByHRLoans
        {
            get
            {
                instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
                string sql = "";
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
                if (HttpContext.Current.Session["Employerid"].ToString() == "11")
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone,b.companyname EmployerName,c.firstname,c.lastname,a.BorrowDate,a.LoanAmount,a.NetAmount ,a.employername FROM LoanApplications a,Employers b ,loanusers c WHERE  a.employerid=b.ID and a.verifiedbyhr='YES'";
                }

                else
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone,b.companyname EmployerName,c.firstname,c.lastname,a.BorrowDate,a.LoanAmount,a.NetAmount FROM LoanApplications a,Employers b,loanusers c WHERE a.verifiedbyhr='YES' AND a.employerid=b.ID and a.employerid  ='" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";
                }

                // string sql = "select a.LoanId,a.BorrowerPhone Phone,b.companyname EmployerName,a.BorrowDate,a.LoanAmount,a.NetAmount FROM LoanApplications a,Employers b WHERE a.acceptrejectflag=1 and b.ID=a.employerid";
                SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            Dictionary<string, object> entry = new Dictionary<string, object>();
                            entry["id"] = rd["loanid"];
                            //u had gven it an alias by the name Phone so it returns the column name as phone instead of borrowerphone.try again
                            entry["firstname"] = rd["firstname"];
                            entry["lastname"] = rd["lastname"];
                            entry["borrowerphone"] = rd["phone"];
                            entry["employername"] = rd["employername"];
                            entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
                            entry["loanamount"] = rd["loanamount"];
                            entry["netamount"] = rd["netamount"];

                            data.Add(entry);
                        }
                    }
                }
                return data;
            }
        }


        public List<Dictionary<string, object>> DisbursedSalaryAdvance
        {
            get
            {
                instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
                string sql = "";
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
                if (HttpContext.Current.Session["Employerid"].ToString() == "11")
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone, b.CompanyName Employername,a.LoanAmount,a.NetAmount,a.BaseAmount,a.ApproverName ,a.employername FROM LoanApplications a,Employers b WHERE  a.employername=b.CompanyName and a.LoanApproved='1' and a.LoanDisbursed='1' and a.vetted='YES' and a.loancode='L0003'";
                }

                else
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone, b.CompanyName Employername,a.LoanAmount,a.NetAmount,a.BaseAmount,a.ApproverName FROM LoanApplications a,Employers b WHERE a.LoanApproved='1' and a.LoanDisbursed='1' and a.vetted='YES' and a.loancode='L0003' and a.Employerid=b.id  AND a.employerid= " + System.Web.HttpContext.Current.Session["employerId"].ToString() + "";
                }
                SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            Dictionary<string, object> entry = new Dictionary<string, object>();
                            entry["id"] = rd["loanid"];
                            entry["phonenumber"] = rd["phone"];
                            entry["employername"] = rd["employername"];
                            entry["loanamount"] = rd["loanamount"];
                            entry["netamount"] = rd["netamount"];
                            entry["baseamount"] = rd["baseamount"];
                            entry["approvername"] = rd["approvername"];
                            data.Add(entry);
                        }
                    }
                }
                return data;
            }
        }


        public List<Dictionary<string, object>> RejectedByHRLoans
        {
            get
            {
                instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
                string sql = "";
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
                if (HttpContext.Current.Session["Employerid"].ToString() == "11")
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone,b.companyname EmployerName,a.BorrowDate,a.LoanAmount,a.NetAmount,a.Hrcomments ,a.employername FROM LoanApplications a,Employers b WHERE  a.employerid=b.ID and a.acceptrejectflag='2'";
                }

                else
                {
                    sql = "select a.LoanId,a.BorrowerPhone Phone,b.companyname EmployerName,a.BorrowDate,a.LoanAmount,a.NetAmount,a.Hrcomments FROM LoanApplications a,Employers b WHERE a.acceptrejectflag='2' and a.employerid=b.ID  AND a.employerid = '" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";
                }

                //string sql = "select LoanId,BorrowerPhone Phone,EmployerName,Borrowdate,LoanAmount,NetAmount FROM LoanApplications WHERE acceptrejectflag=0";
                SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            Dictionary<string, object> entry = new Dictionary<string, object>();
                            entry["id"] = rd["loanid"];
                            //u had gven it an alias by the name Phone so it returns the column name as phone instead of borrowerphone.try again
                            entry["borrowerphone"] = rd["phone"];
                            entry["companyname"] = rd["EmployerName"];
                            entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
                            entry["loanamount"] = rd["loanamount"];
                            entry["netamount"] = rd["netamount"];
                            entry["Hrcomments"] = rd["Hrcomments"];

                            data.Add(entry);
                        }
                    }
                }
                return data;
            }
        }



      
        public List<Dictionary<string, object>> GetUploadedFiles
        {
            get
            {
                string instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
                string sql = "";
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();

                if (HttpContext.Current.Session["EmployerId"]?.ToString() == "11")
                {
                    // Fetch all files if EmployerId matches instapal
                    sql = "SELECT FileId, Name, ContentType, EmployerId FROM tblFiles";
                }
                else
                {
                    // Fetch files specific to the logged-in employer
                    sql = "SELECT FileId, Name, ContentType, EmployerId FROM tblFiles WHERE EmployerId =  ='" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";
                }

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConString"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (HttpContext.Current.Session["EmployerId"]?.ToString() != instapal)
                    {
                        // Add parameter for EmployerId
                        cmd.Parameters.Add("@EmployerId", SqlDbType.Int).Value = Convert.ToInt32(HttpContext.Current.Session["EmployerId"]);
                    }

                    con.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd != null && rd.HasRows)
                        {
                            while (rd.Read())
                            {
                                Dictionary<string, object> entry = new Dictionary<string, object>
                                {
                                    ["fileId"] = rd["FileId"],                // File ID
                                    ["name"] = rd["Name"],                   // File name
                                    ["contentType"] = rd["ContentType"],     // File type (e.g., image/jpeg)
                                    ["employerId"] = rd["EmployerId"]        // Employer ID
                                };

                                data.Add(entry);
                            }
                        }
                    }
                }

                return data;
            }
        }



        public List<Dictionary<string, object>> UnpaidLoans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT loanapplications.borrowerphone as phone ,loanapplications.loanid,loanapplications.borrowdate ,loanapplications.loandisbursedate,loanapplications.loanid,loanapplications.borrowerphone,loanapplications.loanamount,loanapplications.loanbalance,loantype FROM  dbo.loanapplications  where (loanapplications.loancleared is NULL or loanapplications.loancleared='0') and loanapplications.loandisbursed='1'   and loanref not in (select loanref from paymenthistory)   ORDER BY loanapplications.loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  //entry["approvername"] = rd["approvername"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> UnpaidLoansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanBalance > '0' and LoanBalance=LoanAmount and loandisbursed='1' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  entry["approvername"] = rd["approvername"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> PaidLoans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						//string sql = "select a.LoanId,a.BorrowerPhone Phone,b.PaymentDate,a.LoanAmount,a.LoanBalance,a.ApproverName FROM LoanApplications a, LoanRepayment b WHERE a.LoanBalance <= '0' and a.loandisbursed='1' and a.loanbalance=b.balance and a.loanamount=b.borrowamount and a.loanref=b.loanref ORDER BY a.loanid DESC";

						string sql = "select * from loanapplications where loancleared='1'   and loandisbursed='1' ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["borrowerphone"];
										  entry["cleardate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loantype"] = rd["loantype"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> PaidLoansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from loanapplications where loandisbursed='1' and loancleared='1' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "ORDER BY loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["borrowerphone"];
										  entry["cleardate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loantype"] = rd["loantype"];
										  //entry["approvername"] = rd["approvername"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> OverDueLoans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select loanref,actionedby,LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanBalance > '0'and loandisbursed='1' and loancleared='0'  and GETDATE()>expectedcleardate";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["loanref"] = rd["loanref"];
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  entry["approvername"] = rd["actionedby"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> OverDueLoansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select loanref,actionedby,LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE LoanBalance > '0'and loandisbursed='1' and loancleared='0'  and GETDATE()> expectedcleardate " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["loanref"] = rd["loanref"];
										  entry["phonenumber"] = rd["phone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  entry["approvername"] = rd["actionedby"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Tb_Salarycheckoff
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from Tb_Salarycheckoff ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();


										  entry["pid"] = rd["pid"];
										  entry["PhoneNum"] = rd["PhoneNum"];
										  entry["IdNum"] = rd["IdNum"];
										  entry["StaffNum"] = rd["StaffNum"].ToString();
										  entry["Amount"] = rd["Amount"];
										  entry["Balance"] = rd["Balance"];
										  entry["Name"] = rd["Name"].ToString();
										  entry["Remarks"] = rd["Remarks"];
										  entry["PayDate"] = rd["PayDate"];
										  entry["actionedby"] = rd["actionedby"];
										  entry["uploaddate"] = rd["uploaddate"];
										  entry["Expectedamt"] = rd["Expectedamt"];
										  entry["hasVariance"] = rd["hasVariance"];
										  entry["Variance"] = rd["Variance"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> RegisterBanks
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT Bankname,Location,Bankcode,CreateBY,CreateDate FROM Banks";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["Bankname"] = rd["Bankname"];
										  entry["Location"] = rd["Location"];
										  entry["Bankcode"] = rd["Bankcode"];
										  entry["CreateBY"] = rd["CreateBY"];
										  entry["CreateDate"] = rd["CreateDate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> RegisterInsurances
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT name,Location,ContactPerson,CreateBY,CreateDate FROM Insurance";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["name"] = rd["name"];
										  entry["Location"] = rd["Location"];
										  entry["ContactPerson"] = rd["ContactPerson"];
										  entry["CreateBY"] = rd["CreateBY"];
										  entry["CreateDate"] = rd["CreateDate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public SelectList BanksLists
			{
				  get
				  {
						List<object> data = new List<object>();
						string sql = "select Bankname +'-'+ CONVERT(varchar(10), ID) Bankname from Banks";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						//data.Add(new { companyname = "SALVON AFRICA LTD-0", companycode = "0" });
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  data.Add(new { Bankname = rd["Bankname"], BankCode = rd["Bankname"] });
									}
							  }
							  return new SelectList(data, "Bankname", "Bankname", selectedBankCode);
						}
				  }
			}
			public List<Dictionary<string, object>> Buyoffs
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select a.* from LoanUsers a,loanapplications b where a.userid=b.loanid and loancleared='0' and b.loandisbursed ='1'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())

									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["firstname"] = rd["firstname"];
										  entry["middlename"] = rd["middlename"];
										  entry["lastname"] = rd["lastname"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["loanamount"] = rd["loanamount"];
										  entry["principle"] = rd["principle"];
										  entry["rateapplied"] = rd["rateapplied"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> Tb_Salarycheckoff_archive
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from Tb_Salarycheckoff_Archive";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();


										  entry["pid"] = rd["pid"];
										  entry["PhoneNum"] = rd["PhoneNum"];
										  entry["IdNum"] = rd["IdNum"];
										  entry["StaffNum"] = rd["StaffNum"].ToString();
										  entry["Amount"] = rd["Amount"];
										  entry["Balance"] = rd["Balance"];
										  entry["Name"] = rd["Name"].ToString();
										  entry["Remarks"] = rd["Remarks"];
										  entry["PayDate"] = rd["PayDate"];
										  entry["actionedby"] = rd["actionedby"];
										  entry["uploaddate"] = rd["uploaddate"];




										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> PartiallyPaidLoans
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT  distinct(loanapplications.loanid),loanapplications.borrowerphone,loanapplications.borrowdate ,loanapplications.loandisbursedate,loanapplications.loanid,loanapplications.borrowerphone,loanapplications.loanamount,loanapplications.loanbalance,loantype FROM         dbo.paymenthistory INNER JOIN dbo.loanapplications ON dbo.paymenthistory.loanref = dbo.loanapplications.loanref where (loanapplications.loancleared is NULL or loanapplications.loancleared='0') and loanapplications.loandisbursed='1'     ORDER BY loanapplications.loanid DESC";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["borrowerphone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", ""); ;
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", ""); ;
										  //entry["approvername"] = rd["approvername"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> PartiallyPaidLoansDates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT  distinct(loanapplications.loanid),loanapplications.borrowdate,loanapplications.borrowerphone ,loanapplications.borrowdate ,loanapplications.loandisbursedate,loanapplications.loanid,loanapplications.borrowerphone,loanapplications.loanamount,loanapplications.loanbalance,loantype FROM         dbo.paymenthistory INNER JOIN dbo.loanapplications ON dbo.paymenthistory.loanref = dbo.loanapplications.loanref where (loanapplications.loancleared is NULL or loanapplications.loancleared='0') and loanapplications.loandisbursed='1'  " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " ORDER BY loanapplications.loanid DESC";
						//string sql = "select LoanId,BorrowerPhone Phone,BorrowDate,LoanAmount,LoanBalance,LoanDisbursedate,ApproverName FROM LoanApplications WHERE loanbalance>'0' AND loanbalance!=loanamount and loandisbursed='1' " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["loanid"];
										  entry["phonenumber"] = rd["borrowerphone"];
										  entry["borrowdate"] = rd["borrowdate"].ToString().Replace("12:00:00 AM", "");
										  entry["loanamount"] = rd["loanamount"];
										  entry["loanbalance"] = rd["loanbalance"];
										  entry["loandisbursedate"] = rd["loandisbursedate"].ToString().Replace("12:00:00 AM", "");
										  //entry["approvername"] = rd["approvername"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}



			public List<Dictionary<string, object>> RegisteredVendorAdminsApproved
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2,stationcode,StationBranchCode,BankBranchCode FROM tbUsers WHERE approved=1 and Section='V'";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  entry["stationcode"] = rd["stationcode"];
										  entry["StationBranchCode"] = rd["StationBranchCode"];
										  entry["bankbranchcode"] = rd["BankBranchCode"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}





			//\\\\\\\\\\\\


			public List<Dictionary<string, object>> RegisteredChurchUserApproved
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2 FROM tbUsers";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

        public List<Dictionary<string, object>> RegisteredUserApprovedListUsers
        {
            get
            {
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
				string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2 FROM tbUsers WHERE employerId = '" + HttpContext.Current.Session["Employerid"].ToString() + "'";
                SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            Dictionary<string, object> entry = new Dictionary<string, object>();
                            entry["id"] = rd["id"];
                            entry["username"] = rd["username"];
                            entry["fullnames"] = rd["fullnames"];
                            entry["createby"] = rd["CreateBy"];
                            entry["createdate"] = rd["CreateDate"];
                            entry["email1"] = rd["Email1"];
                            entry["email2"] = rd["Email2"];
                            entry["mobile1"] = rd["Mobile1"];
                            entry["mobile2"] = rd["Mobile2"];
                            data.Add(entry);
                        }
                    }
                }
                return data;
            }
        }


        public List<Dictionary<string, object>> Tools
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2 FROM tbUsers";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> RegisteredChurchUserApproveddates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT id,username,fullnames,CreateBy,createDate,Email1,Email2,Mobile1,Mobile2 FROM tbUsers WHERE employerid='" + HttpContext.Current.Session["EmployerId"].ToString().Replace("'", "''") + "'";

                        SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["username"] = rd["username"];
										  entry["fullnames"] = rd["fullnames"];
										  entry["createby"] = rd["CreateBy"];
										  entry["createdate"] = rd["CreateDate"];
										  entry["email1"] = rd["Email1"];
										  entry["email2"] = rd["Email2"];
										  entry["mobile1"] = rd["Mobile1"];
										  entry["mobile2"] = rd["Mobile2"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> Registeredsupermarkets
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select id, supermarketcode, supermarketbranch , supermarketname  from Supermarket order by supermarketname";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["id"] = rd["id"];
										  entry["supermarketcode"] = rd["supermarketcode"];
										  entry["supermarketbranch"] = rd["supermarketbranch"];
										  entry["supermarketname"] = rd["supermarketname"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> RegisteredChurchModify
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select channelid,customerNumber,shortname,EmailAddress,Phonenumber,Sector,Target,Industry,RegDate from customers WHERE CustomerGroup='CHURCHES-C00006' and accountsgenerated=1 AND allaccountslinked=1";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["channelid"] = rd["channelid"];
										  entry["customernumber"] = rd["customernumber"];
										  entry["shortname"] = rd["shortname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["sector"] = rd["sector"];
										  entry["target"] = rd["target"];
										  entry["industry"] = rd["industry"];
										  entry["regdate"] = rd["regdate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> RegisteredEdit
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select * from Stations WHERE Active=1";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["stationid"] = rd["stationid"];
										  entry["StationName"] = rd["StationName"];
										  entry["stationcode"] = rd["stationcode"];
										  entry["churchurl"] = rd["url"];
										  entry["stationmanager"] = rd["stationmanager"];
										  entry["managersemail"] = rd["managersemail"];
										  entry["managersmobile"] = rd["managersmobile"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> ApprovedUsers
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = " select * from Users WHERE Approved=1";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["userid"] = rd["userid"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["emailaddress"] = rd["emailaddress"];
										  entry["phonenumber"] = rd["phonenumber"];
										  entry["gender"] = rd["gender"];
										  entry["dateofbirth"] = rd["dateofbirth"];
										  entry["idorpp"] = rd["idorpp"];
										  entry["vrno"] = rd["vrno"];
										  entry["datecreated"] = rd["datecreated"];
										  entry["dateapproved"] = rd["dateapproved"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> product_rates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from Loancodes";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["loantypeid"] = rd["loantypeid"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["interestrate"] = rd["interestrate"];
										  entry["adminfee"] = rd["adminfee"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Supermarket
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  distinct (supermarketname),supermarketcode from Supermarket";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["supermarketcode"] = rd["supermarketcode"];
										  entry["supermarketname"] = rd["supermarketname"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Supermarketdates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  distinct (supermarketname),supermarketcode from Supermarket" + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " ORDER BY supermarketname"; ;
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["supermarketcode"] = rd["supermarketcode"];
										  entry["supermarketname"] = rd["supermarketname"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> vendors
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from tb_vendors order by vendorname";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["id"] = rd["id"];
										  entry["vendorname"] = rd["vendorname"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> vendorsdates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from tb_vendors " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " order by vendorname";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["id"] = rd["id"];
										  entry["vendorname"] = rd["vendorname"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> Supermarket_Stock
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select top(20000) ItemNo,Description,Vendor,Contact,Discount      from dbo.StockItems order by StockID  desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["ItemNo"] = rd["ItemNo"];
										  entry["Description"] = rd["Description"];
										  entry["Vendor"] = rd["Vendor"];
										  entry["Contact"] = rd["Contact"];
										  entry["Discount"] = rd["Discount"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Supermarket_Stockdates
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select top(20000) ItemNo,Description,Vendor,Contact,Discount      from dbo.StockItems   " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "  order by StockID  desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();

										  entry["ItemNo"] = rd["ItemNo"];
										  entry["Description"] = rd["Description"];
										  entry["Vendor"] = rd["Vendor"];
										  entry["Contact"] = rd["Contact"];
										  entry["Discount"] = rd["Discount"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Supermarketbranch(string supercode)
			{

				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from Supermarket where supermarketcode='" + supercode + "' ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["ID"] = rd["ID"];
										  entry["supermarketname"] = rd["supermarketname"];
										  entry["supermarketcode"] = rd["supermarketcode"];
										  entry["supermarketbranch"] = rd["supermarketbranch"];
										  entry["tillnumber"] = rd["tillnumber"];
										  entry["attendantbame"] = rd["attendantbame"];
										  entry["attendantphone"] = rd["attendantphone"];
										  entry["attendantbame1"] = rd["attendantbame1"];
										  entry["attendantphone1"] = rd["attendantphone1"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Supermarketbranchdates(string supercode)
			{

				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from Supermarket   " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + "  and supermarketcode=  '" + supercode.Trim() + "' ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["ID"] = rd["ID"];
										  entry["supermarketname"] = rd["supermarketname"];
										  entry["supermarketcode"] = rd["supermarketcode"];
										  entry["supermarketbranch"] = rd["supermarketbranch"];
										  entry["tillnumber"] = rd["tillnumber"];
										  entry["attendantbame"] = rd["attendantbame"];
										  entry["attendantphone"] = rd["attendantphone"];
										  entry["attendantbame1"] = rd["attendantbame1"];
										  entry["attendantphone1"] = rd["attendantphone1"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> Supermarket_attendands(string supercode)
			{

				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from Supermarket where ID='" + supercode + "' ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["ID"] = rd["ID"];
										  entry["attendantbame"] = rd["attendantbame"];
										  entry["attendantphone"] = rd["attendantphone"];
										  entry["attendantbame1"] = rd["attendantbame1"];
										  entry["attendantphone1"] = rd["attendantphone1"];
										  entry["supermarketbranch"] = rd["supermarketbranch"];



										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}


			public List<Dictionary<string, object>> Supermarketattendandsh(string supercode)
			{

				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "select  * from Supermarket where supermarketcode='" + supercode + "' ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["ID"] = rd["ID"];
										  entry["attendantbame"] = rd["attendantbame"];
										  entry["attendantphone"] = rd["attendantphone"];
										  entry["attendantbame1"] = rd["attendantbame1"];
										  entry["attendantphone1"] = rd["attendantphone1"];
										  entry["supermarketbranch"] = rd["supermarketbranch"];

										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

        internal List<Dictionary<string, object>> GetRegisteredUsersByCompany(string companyName)
        {
            throw new NotImplementedException();
        }

        public List<Dictionary<string, object>> LoantypesApproval
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT loantypeid,loantype,loancode, interestrate,maxloan,maxperiod,CreateBy,CreateDate  FROM LoanCodes";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["loantypeid"] = rd["loantypeid"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["interestrate"] = rd["interestrate"];
										  entry["maxloan"] = rd["maxloan"];
										  entry["maxperiod"] = rd["maxperiod"];
										  entry["CreateBy"] = rd["CreateBy"];
										  entry["CreateDate"] = rd["CreateDate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> LoantypesApproved
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT loantypeid,loantype,loancode, interestrate,maxloan,maxperiod,CreateBy,CreateDate  FROM LoanCodes";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["loantypeid"] = rd["loantypeid"];
										  entry["loantype"] = rd["loantype"];
										  entry["loancode"] = rd["loancode"];
										  entry["interestrate"] = rd["interestrate"];
										  entry["maxloan"] = rd["maxloan"];
										  entry["maxperiod"] = rd["maxperiod"];
										  entry["CreateBy"] = rd["CreateBy"];
										  entry["CreateDate"] = rd["CreateDate"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> CustomersEnquiries
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT LoanUsers.firstname,LoanUsers.lastname,customerenquiries.messageid, customerenquiries.customerphone phone, customerenquiries.enquiry,enquirytime from LoanUsers INNER JOIN customerenquiries on LoanUsers.phonenumber = customerenquiries.customerphone where responded='0' order by messageid desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["messageid"] = rd["messageid"];
										  entry["customerphone"] = rd["phone"];
										  entry["firstname"] = rd["firstname"];
										  entry["lastname"] = rd["lastname"];
										  entry["enquiry"] = rd["enquiry"];
										  entry["enquirytime"] = rd["enquirytime"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}

			public List<Dictionary<string, object>> RespondedEnquiries
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT messageid, customerphone phone, enquiry,response,enquirytime,responsetime from customerenquiries where responded='1'order by messageid desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["messageid"] = rd["messageid"];
										  entry["customerphone"] = rd["phone"];
										  entry["enquiry"] = rd["enquiry"];
										  entry["response"] = rd["response"];
										  entry["enquirytime"] = rd["enquirytime"];
										  entry["responsetime"] = rd["responsetime"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> ReminderMessages
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT messageid,adminmessage, customerphone, sendtime,sender,sent from AdminMessages order by sendtime desc";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["messageid"] = rd["messageid"];
										  entry["customerphone"] = rd["customerphone"];
										  entry["adminmessage"] = rd["adminmessage"];
										  entry["sendtime"] = rd["sendtime"];
										  entry["sender"] = rd["sender"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> ModifyAccounts
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT * from ChartofAccounts";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["accID"] = rd["accID"];
										  entry["itemname"] = rd["itemname"];
										  entry["accountnumber"] = rd["accountno"];
										  entry["accounttype"] = rd["accounttype"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}
			public List<Dictionary<string, object>> StockItems
			{
				  get
				  {
						List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
						string sql = "SELECT *from StockItems where " + System.Web.HttpContext.Current.Session["SQLSelectionCriteria"].ToString() + " ";
						SqlDataReader rd = blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  Dictionary<string, object> entry = new Dictionary<string, object>();
										  entry["StockID"] = rd["StockID"];
										  entry["itemNo"] = rd["itemNo"];
										  entry["Description"] = rd["Description"];
										  entry["ItemNo"] = rd["ItemNo"];
										  entry["Vendor"] = rd["Vendor"];
										  entry["Contact"] = rd["Contact"];
										  entry["Website"] = rd["Website"];
										  data.Add(entry);
									}
							  }
						}
						return data;
				  }
			}




	  }
}