using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Blazor.Editors.Models;
using DevExpress.ExpressApp.Model;

namespace SenDev.Xaf.Blazor.Columns.Editors;

public class SenDevGridListEditor : DxGridListEditor, ISupportsColumnWidthMode
{
    public SenDevGridListEditor(IModelListView model) : base(model)
    { }

    protected override DxGridColumnWrapperBase CreateColumnWrapper(DxDataColumnBaseModel dataColumnModel)
        => ColumnWidthEditorSupport.CreateGridColumnWrapper(dataColumnModel, this);

    public IModelBlazorColumnWidthMode? ListViewModel => ColumnWidthEditorSupport.GetListViewModel(this);

    public IModelBlazorColumnWidthMode? ColumnsModel => ColumnWidthEditorSupport.GetColumnsModel(this);

    public IModelBlazorColumnWidthMode? ApplicationOptionsModel => ColumnWidthEditorSupport.GetApplicationOptionsModel(this);

    protected override DevExpress.ExpressApp.Editors.ColumnWrapper AddColumnCore(IModelColumn columnInfo)
    {
        if (columnInfo.ModelMember == null && !string.IsNullOrEmpty(columnInfo.PropertyName))
            EnsureColumnValues(columnInfo);
        return base.AddColumnCore(columnInfo);
    }

    private void EnsureColumnValues(IModelColumn column)
    {
        if (column is not DevExpress.ExpressApp.Model.Core.ModelNode node ||
            Model is not IModelObjectView objectView || objectView.ModelClass == null)
            return;

        var member = objectView.ModelClass.FindMember(column.PropertyName);
        if (member == null)
            throw new InvalidOperationException(
                $"[SenDevGridListEditor] Member '{column.PropertyName}' wurde in '{objectView.ModelClass.Name}' nicht gefunden.");
        node.SetValue<IModelMember>(nameof(IModelColumn.ModelMember), member);

        if (string.IsNullOrEmpty(column.FieldName))
            node.SetValue<string>(nameof(IModelColumn.FieldName),
                DevExpress.ExpressApp.Model.DomainLogics.ModelColumnDomainLogic.Get_FieldName(column) ?? column.PropertyName);

        if (column.PropertyEditorType == null)
            node.SetValue<Type>(nameof(IModelColumn.PropertyEditorType),
                DevExpress.ExpressApp.Model.DomainLogics.ModelColumnDomainLogic.Get_PropertyEditorType(column) ?? member.PropertyEditorType);

        if (string.IsNullOrEmpty(column.Caption) && !string.IsNullOrEmpty(member.Caption))
            node.SetValue<string>(nameof(IModelColumn.Caption), member.Caption);
    }
}

