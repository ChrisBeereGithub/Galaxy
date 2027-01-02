import { FilmsAdminPage } from "@/pages/FilmsAdminPage";
import { createFileRoute } from '@tanstack/react-router'

export const Route = createFileRoute('/films-admin')({
  component: FilmsAdminPage,
})