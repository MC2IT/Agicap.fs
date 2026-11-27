namespace Mc2it.Agicap.Authentication

open System.Text.Json

/// Tests the features of the `AccessToken` class.
[<TestClass>]
type AccessTokenTests =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Authentication/AccessToken.json") |> File.ReadAllText
		let accessToken = nonNull (JsonSerializer.Deserialize<AccessToken>(json, JsonSerializerOptions.Web))

		accessToken.HasExpired.ShouldBeFalse();
		accessToken.Scopes |> Should.be [Scopes.PublicApi, Scopes.ImportPaymentFiles, Scopes.ManagePaymentBeneficiaries]);
		accessToken.Type |> Should.be "OAuth");
		accessToken.Value |> Should.be "a1704b4b-7662-432e-a68e-77f414fb836c");
	}
}
