import { ArrowLeft } from "lucide-react";
import React from "react";
import { useNavigate } from "react-router";

type BackButtonProp = {
  label?: string;
};

export const Back = ({ label }: BackButtonProp) => {
  const navigate = useNavigate();
  return (
    <div className=" hover:text-primary text-slate-500 text-sm">
      <button
        type="button"
        onClick={() => navigate(-1)}
        className="flex items-center gap-2"
      >
        <ArrowLeft size={17} />
        <span className="">{label}</span>
      </button>{" "}
    </div>
  );
};
