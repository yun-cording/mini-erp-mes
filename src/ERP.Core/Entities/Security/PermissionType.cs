namespace ERP.Core.Entities.Security;

// 권한 종류: 조회/등록/수정/삭제/승인/내보내기 등 동작 단위
public enum PermissionType
{
    View,
    Create,
    Update,
    Delete,
    Approve,
    Export
}
