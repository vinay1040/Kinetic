
import { useState } from "react";
import { Pencil } from "lucide-react";
import { Modal } from "antd";

import { useAuth } from "@/features/auth/context/AuthContext";
import { ProfileForm } from "@/features/auth/components/profile-form";
import { ProfileInitial } from "./profileInitial";

const AccountProfileHeader = () => {
  const { user } = useAuth();
  const [isProfileModalOpen, setIsProfileModalOpen] = useState(false);

  const profileInitials =
    user?.name
      ?.split(" ")
      .filter(Boolean)
      .map((part) => part[0])
      .slice(0, 2)
      .join("")
      .toUpperCase() || "U";

  return (
    <>
      <section className="flex flex-col items-center justify-center py-6 text-center md:hidden">
        <ProfileInitial className="size-24 text-2xl"/>

        <h1 className="mt-4 text-2xl font-semibold text-[#0B1C30]">
          {user?.name || "My Account"}
        </h1>
        <p className="mt-1 text-sm text-[#434655]">{user?.email}</p>
      </section>

      <Modal
        title="Edit Profile"
        open={isProfileModalOpen}
        onCancel={() => setIsProfileModalOpen(false)}
        footer={null}
        destroyOnHidden
      >
        <ProfileForm onCancel={() => setIsProfileModalOpen(false)} />
      </Modal>
    </>
  );
};

export default AccountProfileHeader;