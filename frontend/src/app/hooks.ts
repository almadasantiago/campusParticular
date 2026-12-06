import { useDispatch, useSelector } from 'react-redux'
import type { AppDispatch, RootState } from './store'

export const useAppDispatch = useDispatch.withTypes<AppDispatch>() /// pasa acciones al store
export const useAppSelector = useSelector.withTypes<RootState>() /// lee la informacion del store global