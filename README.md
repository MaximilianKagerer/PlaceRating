# PlaceRatings

Explore nearby places by latitude, longitude and search radius. The **NearbyInfo** mobile app offers two views of the same search area. One shows the average rating, and the other lists individual places with their address, category, rating and review count.

The [ASP.NET Core API](WebAPI/WebAPI.csproj) handles Google Places requests, user registration and JWT authentication. The [.NET MAUI client](MobileApp/MobileApp/MobileApp.csproj) runs against the local API from an Android emulator. Entity Framework Core stores user accounts in SQLite. Passwords are hashed with BCrypt.

## How ratings are calculated

Each place with a numeric rating contributes once to the average, regardless of its review count. Unrated places are skipped for the average but appear with a rating of zero in the detail response. The API uses the first page returned by Google and applies no restaurant filter.

## Run locally

This snapshot targets .NET 7. Use a compatible SDK and runtime, EF Core CLI 7.0.14 and, for the app, the MAUI Android workload with an Android SDK and emulator. The [root solution](WebAPI.sln) contains the backend. Open the [mobile solution](MobileApp/MobileApp.sln) separately.

The backend uses Google’s [Nearby Search (Legacy)](https://developers.google.com/maps/documentation/places/web-service/legacy/search-nearby). Live searches require a Google Cloud project with access to that endpoint. A key enabled only for Places API (New) will not work with this client.

### 1. Configure and start the backend

Run these commands in Bash or Zsh from the repository root. The local database and the original secret-bearing configuration are excluded. ASP.NET Core reads the settings from environment variables, so no additional settings file is required.

```sh
cd WebAPI
export JwtSettings__Key="$(openssl rand -hex 32)"
printf 'Google Places API key (input hidden): '
read -rs places_key
printf '\n'
export GooglePlacesAPI__ApiKey="$places_key"
unset places_key

dotnet restore WebAPI.csproj
dotnet build WebAPI.csproj --no-restore
dotnet ef database update --project WebAPI.csproj --no-build
dotnet run --project WebAPI.csproj --no-build --launch-profile http
```

If the EF CLI is missing, install it with `dotnet tool install --global dotnet-ef --version 7.0.14`. The [initial migration](WebAPI/Migrations/20250110165139_InitialCreate.cs) creates the tables in `WebAPI/WebAPI_database.db`. Generating a new signing key invalidates earlier tokens.

### 2. Try the API

Open [Swagger UI](http://localhost:5136/swagger) in development mode. Register a disposable account using a username and a password of at least six characters. Log in with the same JSON body and paste the returned token into **Authorize**. For direct HTTP requests use `Authorization: Bearer <token>`.

| Method | Route | Access | Result |
| --- | --- | --- | --- |
| POST | `/api/Authentication/registerNewUser` | Public | Create an account |
| POST | `/api/Authentication/userLogin` | Public | Get a one-hour JWT |
| GET | `/api/TokenVerifiction/verifyToken` | JWT | Verify the current token |
| GET | `/api/GooglePlaces/length-nearby-search` | JWT | Mean rating |
| GET | `/api/GooglePlaces/nearby-info` | JWT | Place details |

Both search routes take the same query parameters. For example, try `latitude=48.89&longitude=8.70&radius=1000` for a 1,000-metre radius in Pforzheim. The spelling of `TokenVerifiction` matches the [original controller](WebAPI/Controllers/TokenVerifictionController.cs).

### 3. Start the Android client

Leave the backend running. Start an Android emulator, open the mobile solution and select the Android target. Alternatively, from a second terminal at the repository root, run

```sh
dotnet build MobileApp/MobileApp/MobileApp.csproj -f net7.0-android -t:Run
```

The [client configuration](MobileApp/MobileApp/MauiProgram.cs) uses `http://10.0.2.2:5136/` to reach the development machine from the emulator. Sign in and select **Av. Rating** or **Rating by Loc.** The configured address is specific to the emulator.

## Local development precautions

Use disposable credentials and keep logs private. The original [mobile service](MobileApp/MobileApp/Services/ApiService.cs) logs request bodies, tokens and authorization headers. The development setup also uses HTTP, and Google requests put the API key in the query string. Avoid public deployment with these settings. Never commit your local settings, database or logs.

## Font credits

The bundled Open Sans Regular and SemiBold fonts credit Google Corporation (2010–2011) and carry the [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0). The following notice applies to those font files only.

<details>
<summary>Open Sans license terms</summary>

```text
                                 Apache License
                           Version 2.0, January 2004
                        http://www.apache.org/licenses/

   TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION

   1. Definitions.

      "License" shall mean the terms and conditions for use, reproduction,
      and distribution as defined by Sections 1 through 9 of this document.

      "Licensor" shall mean the copyright owner or entity authorized by
      the copyright owner that is granting the License.

      "Legal Entity" shall mean the union of the acting entity and all
      other entities that control, are controlled by, or are under common
      control with that entity. For the purposes of this definition,
      "control" means (i) the power, direct or indirect, to cause the
      direction or management of such entity, whether by contract or
      otherwise, or (ii) ownership of fifty percent (50%) or more of the
      outstanding shares, or (iii) beneficial ownership of such entity.

      "You" (or "Your") shall mean an individual or Legal Entity
      exercising permissions granted by this License.

      "Source" form shall mean the preferred form for making modifications,
      including but not limited to software source code, documentation
      source, and configuration files.

      "Object" form shall mean any form resulting from mechanical
      transformation or translation of a Source form, including but
      not limited to compiled object code, generated documentation,
      and conversions to other media types.

      "Work" shall mean the work of authorship, whether in Source or
      Object form, made available under the License, as indicated by a
      copyright notice that is included in or attached to the work
      (an example is provided in the Appendix below).

      "Derivative Works" shall mean any work, whether in Source or Object
      form, that is based on (or derived from) the Work and for which the
      editorial revisions, annotations, elaborations, or other modifications
      represent, as a whole, an original work of authorship. For the purposes
      of this License, Derivative Works shall not include works that remain
      separable from, or merely link (or bind by name) to the interfaces of,
      the Work and Derivative Works thereof.

      "Contribution" shall mean any work of authorship, including
      the original version of the Work and any modifications or additions
      to that Work or Derivative Works thereof, that is intentionally
      submitted to Licensor for inclusion in the Work by the copyright owner
      or by an individual or Legal Entity authorized to submit on behalf of
      the copyright owner. For the purposes of this definition, "submitted"
      means any form of electronic, verbal, or written communication sent
      to the Licensor or its representatives, including but not limited to
      communication on electronic mailing lists, source code control systems,
      and issue tracking systems that are managed by, or on behalf of, the
      Licensor for the purpose of discussing and improving the Work, but
      excluding communication that is conspicuously marked or otherwise
      designated in writing by the copyright owner as "Not a Contribution."

      "Contributor" shall mean Licensor and any individual or Legal Entity
      on behalf of whom a Contribution has been received by Licensor and
      subsequently incorporated within the Work.

   2. Grant of Copyright License. Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non-exclusive, no-charge, royalty-free, irrevocable
      copyright license to reproduce, prepare Derivative Works of,
      publicly display, publicly perform, sublicense, and distribute the
      Work and such Derivative Works in Source or Object form.

   3. Grant of Patent License. Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non-exclusive, no-charge, royalty-free, irrevocable
      (except as stated in this section) patent license to make, have made,
      use, offer to sell, sell, import, and otherwise transfer the Work,
      where such license applies only to those patent claims licensable
      by such Contributor that are necessarily infringed by their
      Contribution(s) alone or by combination of their Contribution(s)
      with the Work to which such Contribution(s) was submitted. If You
      institute patent litigation against any entity (including a
      cross-claim or counterclaim in a lawsuit) alleging that the Work
      or a Contribution incorporated within the Work constitutes direct
      or contributory patent infringement, then any patent licenses
      granted to You under this License for that Work shall terminate
      as of the date such litigation is filed.

   4. Redistribution. You may reproduce and distribute copies of the
      Work or Derivative Works thereof in any medium, with or without
      modifications, and in Source or Object form, provided that You
      meet the following conditions:

      (a) You must give any other recipients of the Work or
          Derivative Works a copy of this License; and

      (b) You must cause any modified files to carry prominent notices
          stating that You changed the files; and

      (c) You must retain, in the Source form of any Derivative Works
          that You distribute, all copyright, patent, trademark, and
          attribution notices from the Source form of the Work,
          excluding those notices that do not pertain to any part of
          the Derivative Works; and

      (d) If the Work includes a "NOTICE" text file as part of its
          distribution, then any Derivative Works that You distribute must
          include a readable copy of the attribution notices contained
          within such NOTICE file, excluding those notices that do not
          pertain to any part of the Derivative Works, in at least one
          of the following places: within a NOTICE text file distributed
          as part of the Derivative Works; within the Source form or
          documentation, if provided along with the Derivative Works; or,
          within a display generated by the Derivative Works, if and
          wherever such third-party notices normally appear. The contents
          of the NOTICE file are for informational purposes only and
          do not modify the License. You may add Your own attribution
          notices within Derivative Works that You distribute, alongside
          or as an addendum to the NOTICE text from the Work, provided
          that such additional attribution notices cannot be construed
          as modifying the License.

      You may add Your own copyright statement to Your modifications and
      may provide additional or different license terms and conditions
      for use, reproduction, or distribution of Your modifications, or
      for any such Derivative Works as a whole, provided Your use,
      reproduction, and distribution of the Work otherwise complies with
      the conditions stated in this License.

   5. Submission of Contributions. Unless You explicitly state otherwise,
      any Contribution intentionally submitted for inclusion in the Work
      by You to the Licensor shall be under the terms and conditions of
      this License, without any additional terms or conditions.
      Notwithstanding the above, nothing herein shall supersede or modify
      the terms of any separate license agreement you may have executed
      with Licensor regarding such Contributions.

   6. Trademarks. This License does not grant permission to use the trade
      names, trademarks, service marks, or product names of the Licensor,
      except as required for reasonable and customary use in describing the
      origin of the Work and reproducing the content of the NOTICE file.

   7. Disclaimer of Warranty. Unless required by applicable law or
      agreed to in writing, Licensor provides the Work (and each
      Contributor provides its Contributions) on an "AS IS" BASIS,
      WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or
      implied, including, without limitation, any warranties or conditions
      of TITLE, NON-INFRINGEMENT, MERCHANTABILITY, or FITNESS FOR A
      PARTICULAR PURPOSE. You are solely responsible for determining the
      appropriateness of using or redistributing the Work and assume any
      risks associated with Your exercise of permissions under this License.

   8. Limitation of Liability. In no event and under no legal theory,
      whether in tort (including negligence), contract, or otherwise,
      unless required by applicable law (such as deliberate and grossly
      negligent acts) or agreed to in writing, shall any Contributor be
      liable to You for damages, including any direct, indirect, special,
      incidental, or consequential damages of any character arising as a
      result of this License or out of the use or inability to use the
      Work (including but not limited to damages for loss of goodwill,
      work stoppage, computer failure or malfunction, or any and all
      other commercial damages or losses), even if such Contributor
      has been advised of the possibility of such damages.

   9. Accepting Warranty or Additional Liability. While redistributing
      the Work or Derivative Works thereof, You may choose to offer,
      and charge a fee for, acceptance of support, warranty, indemnity,
      or other liability obligations and/or rights consistent with this
      License. However, in accepting such obligations, You may act only
      on Your own behalf and on Your sole responsibility, not on behalf
      of any other Contributor, and only if You agree to indemnify,
      defend, and hold each Contributor harmless for any liability
      incurred by, or claims asserted against, such Contributor by reason
      of your accepting any such warranty or additional liability.

   END OF TERMS AND CONDITIONS
```

</details>
