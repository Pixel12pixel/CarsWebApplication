import { useRef, useState, type ChangeEvent, type FormEvent } from "react";
import { useMutation, useQueryClient } from "@tanstack/react-query";

import { queryKeys } from "../queries/queryKeys";
import { carService } from "../Services/carService";

interface Props {
    carId: string;
}

export default function CarPhotoUpload({ carId }: Props) {
    const queryClient = useQueryClient();
    const inputRef = useRef<HTMLInputElement>(null);
    const [file, setFile] = useState<File | null>(null);

    const uploadMutation = useMutation({
        mutationFn: (selectedFile: File) => carService.uploadPhoto(carId, selectedFile),
        onSuccess: async () => {
            setFile(null);
            if (inputRef.current) {
                inputRef.current.value = "";
            }
            await queryClient.invalidateQueries({
                queryKey: queryKeys.car(carId),
            });
        },
    });

    function handleFileChange(event: ChangeEvent<HTMLInputElement>) {
        setFile(event.target.files?.[0] ?? null);
    }

    function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        if (file) {
            uploadMutation.mutate(file);
        }
    }

    return (
        <form className="card p-3 mt-3" onSubmit={handleSubmit}>
            <h2 className="h5">Dodaj zdjęcie</h2>
            <input
                ref={inputRef}
                className="form-control"
                type="file"
                accept="image/jpeg,image/png,image/webp"
                onChange={handleFileChange}
            />
            <button
                className="btn btn-primary mt-3"
                type="submit"
                disabled={!file || uploadMutation.isPending}
            >
                {uploadMutation.isPending ? "Wysyłanie..." : "Wyślij zdjęcie"}
            </button>
            {uploadMutation.isError && (
                <p className="alert alert-danger mt-2 mb-0">
                    {uploadMutation.error.message}
                </p>
            )}
        </form>
    );
}
