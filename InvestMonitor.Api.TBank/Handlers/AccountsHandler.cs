using Invest.Data.Models.TradeModels;
using Microsoft.VisualStudio.Threading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkoff.InvestApi;
using Tinkoff.InvestApi.V1;

namespace InvestMonitor.Api.TBank.Handlers
{
    internal class AccountsHandler
    {
        private InvestApiClient ApiClient { get; set; }

        private InvestAccount Account { get; set; }

        private bool IsSandbox { get; set; }

        public AccountsHandler(InvestApiClient apiClient, bool isSabdbox) 
        {
            ApiClient = apiClient;
            IsSandbox = isSabdbox;
        }

        internal async Task<InvestAccount> GetAccountAsync()
        {
            Task<Account> accountTask;

            if (IsSandbox)
            {
                accountTask = GetSandboxAccountAsync();
            }
            else
            {
                accountTask = GetWarAccountAsync();
            }

            var account = await accountTask;

            var result = new InvestAccount()
            {
                AccountId = account.Id,
            };

            Account = result;

            return result;
        }

        private async Task<Account> GetWarAccountAsync()
        {
            var accounts = await ApiClient.Users.GetAccountsAsync(new GetAccountsRequest());
            if (accounts.Accounts.FirstOrDefault() is var account && account != null)
            {
                return account;
            }

            throw new Exception("Account not found!");
        }

        private async Task<Account> GetSandboxAccountAsync()
        {
            var accounts = await ApiClient.Sandbox.GetSandboxAccountsAsync(new GetAccountsRequest());
            if (accounts.Accounts.FirstOrDefault() is var account && account == null)
            {
                var openAccountRequest = new OpenSandboxAccountRequest()
                {
                    Name = "Sandbox Account"
                };

                var openAccountResponce = await ApiClient.Sandbox.OpenSandboxAccountAsync(openAccountRequest);
                if (!string.IsNullOrEmpty(openAccountResponce.AccountId))
                {
                    accounts = await ApiClient.Sandbox.GetSandboxAccountsAsync(new GetAccountsRequest());
                    if (accounts.Accounts.FirstOrDefault() is var account2 && account2 != null)
                    {
                        account = account2;
                    }
                    else
                    {
                        throw new Exception("Cannot Get or create account");
                    }
                }
            }

            await SetAccountBallanceAsync(100000);

            return account;
        }

        private async Task SetAccountBallanceAsync(int sum)
        {
            var portfolioRequest = new PortfolioRequest()
            {
                AccountId = Account.AccountId,
                Currency = PortfolioRequest.Types.CurrencyRequest.Rub
            };

            var portfolioResponse = await ApiClient.Sandbox.GetSandboxPortfolioAsync(portfolioRequest);

            // RUB000UTSTOM

            var rubPosition = portfolioResponse.Positions.FirstOrDefault(x => x.Figi == "RUB000UTSTOM");

            if (rubPosition == null || rubPosition.Quantity.Units < sum)
            {
                var payInRequest = new SandboxPayInRequest()
                {
                    AccountId = Account.AccountId,
                    Amount = new MoneyValue() { Units = sum }
                };

                await ApiClient.Sandbox.SandboxPayInAsync(payInRequest);

                portfolioResponse = await ApiClient.Sandbox.GetSandboxPortfolioAsync(portfolioRequest);
                rubPosition = portfolioResponse.Positions.FirstOrDefault(x => x.Figi == "RUB000UTSTOM");

                if (rubPosition == null || rubPosition.Quantity.Units < sum)
                {
                    throw new Exception("Fail to pay in to sandbox account!");
                }
            }
        }

        internal async Task<PortfolioResponse> GetPortfolio()
        {
            if (this.Account == null)
            {
                this.Account = await GetAccountAsync();
            }

            var portfolioRequest = new PortfolioRequest()
            {
                AccountId = Account.AccountId,
                Currency = PortfolioRequest.Types.CurrencyRequest.Rub
            };

            if (IsSandbox)
            {
                return await ApiClient.Sandbox.GetSandboxPortfolioAsync(portfolioRequest);
            }
            else
            {
                return await ApiClient.Operations.GetPortfolioAsync(portfolioRequest);
            }
        }
    }
}
