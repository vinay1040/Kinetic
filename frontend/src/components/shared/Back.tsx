import { ArrowLeft } from "lucide-react";
import { useNavigate } from "react-router";

type BackButtonProps = {
  label?: string;
  fallbackTo?: string;
  className?: string;
};

export const Back = ({
  label = "Back",
  fallbackTo,
  className,
}: BackButtonProps) => {
  const navigate = useNavigate();
  const handleBack = (): void => {
    if (fallbackTo) {
      navigate(fallbackTo, { replace: true });
    } else {
      navigate(-1);
    }
  };

  return (
    <button
      type="button"
      onClick={handleBack}
      className={`inline-flex cursor-pointer items-center gap-2 text-sm text-slate-500 transition-colors hover:text-primary ${className}`}
    >
      <ArrowLeft size={17} />
      <span>{label}</span>
    </button>
  );
};
