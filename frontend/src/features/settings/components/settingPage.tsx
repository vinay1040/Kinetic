import { useState } from "react";

import { ProfileForm } from "@/features/auth/components/profile-form";
import { PersonalInformation } from "./personalInformation";
import { SavedAddresses } from "./SavedAddress";
import { AccountSecurity } from "./AccountSecurity";
import { SavedAddressesPanel } from "../../addresses/components/SavedAddressPanel";
import { SecurityPage } from "../../auth/components/SecurityPage";
import { Back } from "@/components/shared/Back";

export const SettingPage = () => {
  const [activeSection, setActiveSection] = useState<
    "profile" | "addresses" | "security" | null
  >(null);
  return (
    <div className="mx-auto max-w-5xl space-y-6">
      {!activeSection && <Back label="Back" fallbackTo="/profile" className="lg:hidden"/>}
      <div className="overflow-hidden  border-slate-200 bg-white">
        {activeSection === null ? (
          <>
            <PersonalInformation onClick={() => setActiveSection("profile")} />
            <SavedAddresses onClick={() => setActiveSection("addresses")} />
            <AccountSecurity onClick={() => setActiveSection("security")} />
          </>
        ) : (
          <div className="p-6">
            <button
              type="button"
              onClick={() => setActiveSection(null)}
              className="mb-5 text-sm text-slate-500 hover:text-slate-900"
            >
              ← Back to settings
            </button>

            {activeSection === "profile" && (
              <>
                <h2 className="mb-5 text-lg font-semibold">
                  Edit Personal Information
                </h2>
                <ProfileForm onCancel={() => setActiveSection(null)} />
              </>
            )}

            {activeSection === "addresses" && <SavedAddressesPanel />}
            {activeSection === "security" && <SecurityPage />}
          </div>
        )}
      </div>
    </div>
  );
};
