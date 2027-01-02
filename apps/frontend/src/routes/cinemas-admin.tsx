import {CinemasAdminPage} from "@/pages/CinemasAdminPage";
import {createFileRoute} from '@tanstack/react-router'

export const Route=createFileRoute('/cinemas-admin')({
  component: CinemasAdminPage,
})